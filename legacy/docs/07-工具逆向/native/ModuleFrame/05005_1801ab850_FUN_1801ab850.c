
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1801ab850(longlong param_1)

{
  int iVar1;
  int iVar2;
  undefined4 uVar3;
  int iVar4;
  int *piVar5;
  longlong *plVar6;
  longlong *plVar7;
  undefined8 uVar8;
  longlong lVar9;
  int iVar10;
  bool bVar11;
  undefined1 auStack_98 [32];
  int local_78 [2];
  longlong local_70 [4];
  undefined8 *local_50;
  undefined4 local_48;
  undefined1 local_40 [48];
  ulonglong local_10;
  
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  iVar1 = 0;
  local_48 = 0;
  if (*(longlong *)(param_1 + 0x10) != 0) {
    iVar1 = FUN_1801953a0();
  }
  iVar1 = iVar1 + 0x18;
  if (*(char *)(param_1 + 0x44) == '\0') {
    iVar4 = (int)**(undefined8 **)(param_1 + 0x48);
  }
  else {
    iVar4 = (int)(*(undefined8 **)(param_1 + 0x48))[1];
  }
  if (iVar4 != 0) {
    FUN_1801ad520(param_1 + 0x38,local_78);
    iVar10 = iVar4 * 0x20;
    iVar1 = iVar1 + iVar10;
    if (local_78[0] == 1) {
      uVar8 = local_50[4];
    }
    else {
      uVar8 = *(undefined8 *)(local_70[0] + 0x10);
    }
    iVar2 = FUN_1801ae950(uVar8);
    if (iVar2 == 9) {
      iVar1 = iVar1 + iVar10;
    }
    if (local_78[0] == 1) {
      lVar9 = local_50[4];
    }
    else {
      lVar9 = *(longlong *)(local_70[0] + 0x10);
    }
    uVar3 = FUN_1801aea00(lVar9 + 0x10);
    switch(uVar3) {
    case 1:
    case 3:
    case 6:
    case 8:
      iVar1 = iVar1 + iVar4 * 4;
      break;
    case 2:
    case 4:
    case 5:
      iVar1 = iVar1 + iVar4 * 8;
      break;
    case 7:
      iVar1 = iVar1 + iVar4;
      break;
    case 9:
      iVar1 = iVar1 + iVar10;
      break;
    case 10:
      do {
        piVar5 = (int *)FUN_1801adab0(param_1 + 0x38,local_40);
        if (local_78[0] == *piVar5) {
          if (local_78[0] == 0) {
            return iVar1;
          }
          if (local_78[0] == 1) {
            bVar11 = local_50 == *(undefined8 **)(piVar5 + 10);
          }
          else {
            bVar11 = local_70[0] == *(longlong *)(piVar5 + 2);
          }
          if (bVar11) {
            return iVar1;
          }
        }
        if (local_78[0] == 1) {
          lVar9 = local_50[4];
        }
        else {
          lVar9 = *(longlong *)(local_70[0] + 0x10);
        }
        plVar6 = (longlong *)FUN_1801aa1f0(lVar9 + 0x10);
        plVar7 = (longlong *)(**(code **)(*plVar6 + 0xa8))(plVar6);
        iVar4 = (**(code **)(*plVar7 + 0x18))(plVar7,plVar6);
        iVar1 = iVar1 + iVar4;
        if (local_78[0] == 1) {
          local_50 = (undefined8 *)*local_50;
        }
        else {
          FUN_1801a89c0(local_70);
        }
      } while( true );
    }
  }
  return iVar1;
}

