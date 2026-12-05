
ulonglong FUN_1801866b0(undefined8 param_1,longlong param_2,longlong param_3)

{
  undefined8 *in_RAX;
  
  if (*(ulonglong *)(param_3 + 0x10) <= *(ulonglong *)(*(longlong *)(param_2 + 8) + 0x10)) {
    in_RAX = (undefined8 *)
             FUN_1801902b0(*(longlong *)(param_2 + 8),0,*(ulonglong *)(param_3 + 0x10),param_3,0,
                           0xffffffffffffffff);
    if ((int)in_RAX == 0) {
      in_RAX = *(undefined8 **)(param_2 + 8);
      if (in_RAX[2] != *(longlong *)(param_3 + 0x10)) {
        if (0xf < (ulonglong)in_RAX[3]) {
          in_RAX = (undefined8 *)*in_RAX;
        }
        if (*(char *)((longlong)in_RAX + *(longlong *)(param_3 + 0x10)) != '.') goto LAB_180186719;
      }
      return CONCAT71((int7)((ulonglong)in_RAX >> 8),1);
    }
  }
LAB_180186719:
  return (ulonglong)in_RAX & 0xffffffffffffff00;
}

