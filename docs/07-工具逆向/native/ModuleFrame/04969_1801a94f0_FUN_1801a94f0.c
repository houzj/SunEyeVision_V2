
longlong FUN_1801a94f0(undefined8 param_1,undefined8 *param_2,undefined8 *param_3)

{
  int iVar1;
  int *piVar2;
  int *piVar3;
  
  piVar2 = (int *)*param_3;
  piVar3 = (int *)*param_2;
  iVar1 = *piVar3;
  if (iVar1 != *piVar2) {
    return (ulonglong)(uint3)((uint)iVar1 >> 8) << 8;
  }
  if (iVar1 == 0) {
    return 1;
  }
  if (iVar1 == 1) {
    return CONCAT71((int7)((ulonglong)*(longlong *)(piVar2 + 10) >> 8),
                    *(longlong *)(piVar3 + 10) == *(longlong *)(piVar2 + 10));
  }
  return CONCAT71((int7)((ulonglong)*(longlong *)(piVar2 + 2) >> 8),
                  *(longlong *)(piVar3 + 2) == *(longlong *)(piVar2 + 2));
}

