
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18019f750(undefined8 *param_1)

{
  int iVar1;
  int iVar2;
  int iVar3;
  longlong lVar4;
  int *piVar5;
  undefined1 auStack_48 [32];
  int local_28;
  undefined8 *local_20;
  ulonglong local_18;
  
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  iVar3 = 0;
  local_28 = 0;
  local_20 = param_1;
  iVar1 = FUN_180191bd0();
  if (0 < iVar1) {
    lVar4 = 0;
    do {
      piVar5 = (int *)(*(longlong *)*param_1 + lVar4);
      iVar1 = piVar5[1];
      if (iVar1 == 0) {
        if ((uint)(*piVar5 << 3) < 0x80) {
          iVar1 = 1;
        }
        else {
          iVar1 = FUN_1801a6f90();
        }
        iVar2 = FUN_1801a6fd0(*(undefined8 *)(piVar5 + 2));
        iVar2 = iVar2 + iVar1;
LAB_18019f8e2:
        iVar3 = iVar3 + iVar2;
      }
      else {
        if (iVar1 == 1) {
          if ((*piVar5 << 3 | 5U) < 0x80) {
            iVar2 = 1;
            iVar3 = iVar3 + 4;
          }
          else {
            iVar2 = FUN_1801a6f90();
            iVar3 = iVar3 + 4;
          }
          goto LAB_18019f8e2;
        }
        if (iVar1 == 2) {
          if ((*piVar5 << 3 | 1U) < 0x80) {
            iVar2 = 1;
            iVar3 = iVar3 + 8;
          }
          else {
            iVar2 = FUN_1801a6f90();
            iVar3 = iVar3 + 8;
          }
          goto LAB_18019f8e2;
        }
        if (iVar1 == 3) {
          if ((*piVar5 << 3 | 2U) < 0x80) {
            iVar1 = 1;
          }
          else {
            iVar1 = FUN_1801a6f90();
          }
          if ((uint)*(undefined8 *)(*(longlong *)(piVar5 + 2) + 0x10) < 0x80) {
            iVar3 = iVar3 + iVar1 + *(int *)(*(longlong *)(piVar5 + 2) + 0x10) + 1;
          }
          else {
            iVar2 = FUN_1801a6f90();
            iVar3 = iVar3 + iVar1 + *(int *)(*(longlong *)(piVar5 + 2) + 0x10) + iVar2;
          }
        }
        else if (iVar1 == 4) {
          if ((*piVar5 << 3 | 3U) < 0x80) {
            iVar1 = 1;
          }
          else {
            iVar1 = FUN_1801a6f90();
          }
          iVar2 = FUN_18019f750(*(undefined8 *)(piVar5 + 2));
          iVar3 = iVar3 + iVar2 + iVar1;
          if ((*piVar5 << 3 | 4U) < 0x80) {
            iVar2 = 1;
          }
          else {
            iVar2 = FUN_1801a6f90();
          }
          goto LAB_18019f8e2;
        }
      }
      lVar4 = lVar4 + 0x10;
      iVar2 = local_28 + 1;
      local_28 = iVar2;
      iVar1 = FUN_180191bd0(local_20);
      param_1 = local_20;
    } while (iVar2 < iVar1);
  }
  return iVar3;
}

