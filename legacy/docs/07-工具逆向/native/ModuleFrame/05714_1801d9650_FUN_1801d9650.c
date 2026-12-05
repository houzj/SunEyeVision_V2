
ulonglong FUN_1801d9650(longlong param_1,longlong *param_2,undefined4 *param_3)

{
  int iVar1;
  ulonglong in_RAX;
  int *piVar2;
  int local_res8 [8];
  
  iVar1 = *(int *)(param_1 + 0x18);
  if (iVar1 < *(int *)(param_1 + 0x10)) {
    local_res8[0] = *(int *)(param_1 + 0x10) - iVar1;
    piVar2 = local_res8;
    if (*(int *)(param_1 + 0x14) <= local_res8[0]) {
      piVar2 = (int *)(param_1 + 0x14);
    }
    *(int *)(param_1 + 0x1c) = *piVar2;
    *param_2 = (longlong)iVar1 + *(longlong *)(param_1 + 8);
    *param_3 = *(undefined4 *)(param_1 + 0x1c);
    *(int *)(param_1 + 0x18) = *(int *)(param_1 + 0x18) + *(int *)(param_1 + 0x1c);
    return CONCAT71((uint7)(uint3)((uint)*(int *)(param_1 + 0x1c) >> 8),1);
  }
  *(undefined4 *)(param_1 + 0x1c) = 0;
  return in_RAX & 0xffffffffffffff00;
}

