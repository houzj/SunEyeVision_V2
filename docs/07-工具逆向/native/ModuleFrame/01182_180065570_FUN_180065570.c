
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180065570(longlong param_1)

{
  int iVar1;
  int *piVar2;
  undefined8 *puVar3;
  char cVar4;
  int iVar5;
  undefined8 **ppuVar6;
  undefined8 *puVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  int *piVar11;
  int *piVar12;
  undefined1 auStack_98 [32];
  undefined4 local_78;
  int local_70;
  int *local_68;
  undefined8 *local_60;
  undefined8 *local_58;
  undefined8 *local_50;
  undefined8 local_48;
  void *local_40 [3];
  ulonglong local_28;
  ulonglong local_20;
  
  local_48 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  piVar2 = *(int **)(param_1 + 1000);
  for (piVar11 = *(int **)(param_1 + 0x3e0); piVar11 != piVar2; piVar11 = piVar11 + 10) {
    iVar1 = *piVar11;
    puVar7 = *(undefined8 **)(param_1 + 0x500);
    cVar4 = *(char *)((longlong)puVar7[1] + 0x19);
    puVar3 = puVar7;
    puVar10 = (undefined8 *)puVar7[1];
    while (cVar4 == '\0') {
      if (*(int *)(puVar10 + 4) < iVar1) {
        puVar9 = (undefined8 *)puVar10[2];
        puVar10 = puVar3;
      }
      else {
        puVar9 = (undefined8 *)*puVar10;
      }
      puVar3 = puVar10;
      puVar10 = puVar9;
      cVar4 = *(char *)((longlong)puVar9 + 0x19);
    }
    if ((puVar3 == puVar7) || (iVar1 < *(int *)(puVar3 + 4))) {
      local_58 = puVar7;
      ppuVar6 = &local_58;
    }
    else {
      local_50 = puVar3;
      ppuVar6 = &local_50;
    }
    if (*ppuVar6 != *(undefined8 **)(param_1 + 0x500)) {
      iVar5 = FUN_18005d4c0(puVar10,iVar1,(*ppuVar6)[5]);
      if ((iVar5 != 0) && (cVar4 = FUN_18001dbc0(4), cVar4 != '\0')) {
        puVar7 = (undefined8 *)FUN_18008f870(local_40,iVar5);
        if (0xf < (ulonglong)puVar7[3]) {
          puVar7 = (undefined8 *)*puVar7;
        }
        if (*(ulonglong *)(piVar11 + 8) < 0x10) {
          piVar12 = piVar11 + 2;
        }
        else {
          piVar12 = *(int **)(piVar11 + 2);
        }
        uVar8 = FUN_18001db50();
        local_78 = 0x1ac5;
        local_70 = iVar1;
        local_68 = piVar12;
        local_60 = puVar7;
        FUN_180015b40(uVar8,4,"[%s@%d] Restore module[%d, %s] data failed, error code=%s",
                      "CControlDelegate::RestoreGlobalModuleData");
        if (0xf < local_28) {
          operator_delete(local_40[0]);
        }
      }
    }
  }
  return 0;
}

