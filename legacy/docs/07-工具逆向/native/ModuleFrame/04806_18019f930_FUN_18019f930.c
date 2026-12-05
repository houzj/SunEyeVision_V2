
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18019f930(undefined8 *param_1)

{
  uint uVar1;
  longlong lVar2;
  int iVar3;
  int iVar4;
  int iVar5;
  int iVar6;
  longlong lVar7;
  undefined1 auStack_48 [32];
  undefined4 local_28;
  ulonglong local_20;
  
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_48;
  iVar5 = 0;
  local_28 = 0;
  iVar6 = 0;
  iVar3 = FUN_180191bd0();
  if (0 < iVar3) {
    lVar7 = 0;
    do {
      lVar2 = *(longlong *)*param_1;
      if (*(int *)(lVar2 + 4 + lVar7) == 3) {
        iVar5 = iVar5 + DAT_180210634;
        if (*(uint *)(lVar2 + lVar7) < 0x80) {
          iVar3 = 1;
        }
        else {
          iVar3 = FUN_1801a6f90();
        }
        uVar1 = *(uint *)(*(longlong *)(lVar2 + 8 + lVar7) + 0x10);
        if (uVar1 < 0x80) {
          iVar4 = 1;
        }
        else {
          iVar4 = FUN_1801a6f90(uVar1);
        }
        iVar5 = iVar5 + iVar3 + iVar4 + uVar1;
      }
      iVar6 = iVar6 + 1;
      lVar7 = lVar7 + 0x10;
      iVar3 = FUN_180191bd0(param_1);
    } while (iVar6 < iVar3);
  }
  return iVar5;
}

