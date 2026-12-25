using UnityEngine;
using System.Collections; // 导入System.Collections命名空间（本脚本当前未直接使用，保留原样）
using System.Collections.Generic; // 导入System.Collections.Generic命名空间（本脚本当前未直接使用，保留原样）

public class MouseLook : MonoBehaviour
{
    [Header("Min & Max camera view")]
    private const float YMin = -50f; // 相机垂直旋转的最小角度（单位：度），防止相机旋转过低
    private const float YMax = 50f; // 相机垂直旋转的最大角度（单位：度），防止相机旋转过高

    [Header("Camera view")]
    public Transform lookAt; // 相机旋转的目标对象，用于表示相机的旋转中心。
    public Transform player; // 玩家对象的Transform组件，用于表示玩家的位置和旋转。

    [Header("Camera Position")]
    public float CameraDistance = 10f; // 相机与玩家之间的距离，用于控制相机的位置。
    public float currentX = 0.0f; // 当前相机的水平旋转角度（单位：度），用于控制相机的水平旋转。
    public float currentY = 0.0f; // 当前相机的垂直旋转角度（单位：度），用于控制相机的垂直旋转。
    public float CameraSensitivity = 4f; // 相机旋转的灵敏度，用于控制相机旋转的速度。

    public FloatingJoystick floatingjoystick; // 浮动摇杆对象的FloatingJoystick组件，用于表示浮动摇杆的位置和旋转。

    private void LateUpdate()
    {
        currentX += floatingjoystick.Horizontal * CameraSensitivity * Time.deltaTime; // 根据浮动摇杆的水平输入和相机灵敏度计算当前相机的水平旋转角度
        currentY -= floatingjoystick.Vertical * CameraSensitivity * Time.deltaTime; // 根据浮动摇杆的垂直输入和相机灵敏度计算当前相机的垂直旋转角度

        currentY = Mathf.Clamp(currentY, YMin, YMax); // 将当前相机的垂直旋转角度限制在最小值和最大值之间，防止相机旋转过低或过高
        Vector3 Direction = new Vector3(0, 0, -CameraDistance); // 定义一个方向向量，用于表示相机与玩家之间的距离
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0); // 根据当前相机的旋转角度创建一个四元数表示相机的旋转
        transform.position = lookAt.position + rotation * Direction; // 根据相机的旋转和方向向量计算相机的位置，并将其设置为相机的Transform组件的位置
        transform.LookAt(lookAt.position); // 让相机始终朝向目标对象的位置
    }

    
}
