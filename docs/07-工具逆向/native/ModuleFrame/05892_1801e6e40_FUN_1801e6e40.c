
ulonglong FUN_1801e6e40(longlong *param_1,undefined8 param_2,undefined8 param_3)

{
  int *piVar1;
  DWORD *pDVar2;
  int iVar3;
  DWORD dwErrCode;
  ulonglong uVar4;
  uint *puVar5;
  LPVOID pvVar6;
  uint local_res8 [2];
  undefined8 local_48;
  int *local_40;
  uint *local_38;
  code *local_30;
  undefined8 *local_28;
  LPVOID local_20;
  
  pvVar6 = (LPVOID)0x0;
  local_res8[0] = 0;
  if ((param_1 == (longlong *)0x0) || (*param_1 == 0)) {
    return 0x16;
  }
  if (*param_1 == -1) {
    uVar4 = FUN_1801e6d10();
    local_res8[0] = (uint)uVar4;
    if ((uVar4 & 0xffffffef) != 0) {
      return uVar4;
    }
  }
  piVar1 = (int *)*param_1;
  iVar3 = FUN_1801e8a50(piVar1 + 6);
  if (iVar3 == 0) {
    *piVar1 = *piVar1 + 1;
    iVar3 = FUN_1801e8790(piVar1 + 6);
    pDVar2 = DAT_1802b19a8;
    if (iVar3 == 0) {
      local_38 = local_res8;
      local_30 = FUN_1801e70e0;
      local_28 = &local_48;
      local_48 = param_2;
      local_40 = piVar1;
      if (DAT_1802b19a8 != (DWORD *)0x0) {
        dwErrCode = GetLastError();
        pvVar6 = TlsGetValue(*pDVar2);
        SetLastError(dwErrCode);
      }
      local_20 = pvVar6;
      FUN_1801e5ce0(DAT_1802b19a8,&local_30);
      local_res8[0] = FUN_1801e51b0(param_2);
      if ((local_res8[0] == 0) && (iVar3 = FUN_1801e8910(piVar1 + 4,param_3), iVar3 != 0)) {
        puVar5 = (uint *)_errno();
        local_res8[0] = *puVar5;
      }
      FUN_1801e7550(1);
      goto LAB_1801e6eb7;
    }
  }
  puVar5 = (uint *)_errno();
  local_res8[0] = *puVar5;
LAB_1801e6eb7:
  return (ulonglong)local_res8[0];
}

