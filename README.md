# Unity Transform Demo

## 简介

演示Unity中Transform组件的位置、旋转、缩放操作。

## 基本原理

Transform是每个GameObject必备的组件，控制物体在3D空间中的：
- position：世界坐标位置
- rotation：旋转（四元数）
- localScale：本地缩放

## 教程

### 位置操作

```csharp
// 直接设置
transform.position = new Vector3(1, 2, 3);

// 相对移动
transform.Translate(Vector3.forward * speed);

// 平滑移动
transform.position = Vector3.Lerp(current, target, t);
```

### 旋转操作

```csharp
// 相对旋转
transform.Rotate(0, 90, 0);

// 绕点旋转
transform.RotateAround(point, axis, angle);

// 面向目标
transform.LookAt(target);
```

### 常用Vector3

```csharp
Vector3.forward  // (0, 0, 1)
Vector3.back     // (0, 0, -1)
Vector3.up       // (0, 1, 0)
Vector3.down     // (0, -1, 0)
Vector3.left     // (-1, 0, 0)
Vector3.right    // (1, 0, 0)
```
