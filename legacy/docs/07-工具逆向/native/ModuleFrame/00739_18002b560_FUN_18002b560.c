
void FUN_18002b560(longlong *param_1,longlong param_2)

{
  undefined1 *puVar1;
  int iVar2;
  undefined8 uVar3;
  longlong lVar4;
  short sVar5;
  ulonglong uVar6;
  longlong *plVar7;
  int iVar8;
  longlong lVar9;
  ulonglong uVar10;
  ulonglong uVar11;
  
  uVar3 = (**(code **)(*param_1 + 0x18))();
  FUN_180031010(param_1 + 2,uVar3);
  sVar5 = (short)param_1[10];
  uVar10 = 0;
  uVar6 = uVar10;
  do {
    uVar11 = uVar6 + 1;
    *(char *)(uVar6 + param_1[2]) = (char)sVar5;
    sVar5 = sVar5 >> 8;
    uVar6 = uVar11;
  } while (uVar11 < 2);
  sVar5 = *(short *)((longlong)param_1 + 0x52);
  uVar6 = uVar10;
  do {
    uVar6 = uVar6 + 1;
    *(char *)(param_1[2] + 1 + uVar6) = (char)sVar5;
    sVar5 = sVar5 >> 8;
  } while (uVar6 < 2);
  sVar5 = *(short *)((longlong)param_1 + 0x54);
  uVar6 = uVar10;
  do {
    uVar6 = uVar6 + 1;
    *(char *)(param_1[2] + 3 + uVar6) = (char)sVar5;
    sVar5 = sVar5 >> 8;
    uVar11 = uVar10;
  } while (uVar6 < 2);
  do {
    uVar6 = uVar11 + 1;
    *(undefined1 *)((longlong)((int)uVar11 + 6) + param_1[2]) =
         *(undefined1 *)((longlong)param_1 + uVar11 + 0x56);
    uVar11 = uVar6;
  } while (uVar6 < 8);
  sVar5 = *(short *)((longlong)param_1 + 0x5e);
  uVar6 = uVar10;
  do {
    uVar6 = uVar6 + 1;
    *(char *)(param_1[2] + 0xd + uVar6) = (char)sVar5;
    sVar5 = sVar5 >> 8;
  } while (uVar6 < 2);
  iVar8 = (int)param_1[0xc];
  uVar6 = uVar10;
  do {
    uVar6 = uVar6 + 1;
    *(char *)(param_1[2] + 0xf + uVar6) = (char)iVar8;
    iVar8 = iVar8 >> 8;
  } while (uVar6 < 2);
  lVar9 = param_1[0xd];
  iVar8 = (int)param_1[0xe] - (int)lVar9;
  if (iVar8 != 0) {
    do {
      puVar1 = (undefined1 *)(uVar10 + lVar9);
      iVar2 = (int)uVar10;
      uVar10 = uVar10 + 1;
      *(undefined1 *)((longlong)(iVar2 + 0x12) + param_1[2]) = *puVar1;
    } while (uVar10 < (ulonglong)(longlong)iVar8);
  }
  FUN_180026200(param_1,param_2);
  sVar5 = (short)param_1[0x10];
  lVar9 = param_1[5] + 4;
  if (sVar5 == 0x36) {
    (**(code **)(param_1[0x3c] + 0x10))(param_1 + 0x3c,lVar9 + param_2);
    lVar4 = param_1[0x3c];
    plVar7 = param_1 + 0x3c;
  }
  else if (sVar5 == 0xbc) {
    (**(code **)(param_1[0x20] + 0x10))(param_1 + 0x20,lVar9 + param_2);
    lVar4 = param_1[0x20];
    plVar7 = param_1 + 0x20;
  }
  else if (sVar5 == 0x221) {
    (**(code **)(param_1[0x11] + 0x10))(param_1 + 0x11,lVar9 + param_2);
    lVar4 = param_1[0x11];
    plVar7 = param_1 + 0x11;
  }
  else {
    if (sVar5 != 0x4bc) goto LAB_18002b76f;
    (**(code **)(param_1[0x2e] + 0x10))(param_1 + 0x2e,lVar9 + param_2);
    lVar4 = param_1[0x2e];
    plVar7 = param_1 + 0x2e;
  }
  lVar4 = (**(code **)(lVar4 + 0x20))(plVar7);
  lVar9 = lVar9 + lVar4;
LAB_18002b76f:
  lVar4 = (**(code **)(param_1[0x48] + 0x18))(param_1 + 0x48);
  if (lVar4 != 0) {
    (**(code **)(param_1[0x48] + 0x10))(param_1 + 0x48,lVar9 + param_2);
  }
                    /* WARNING: Could not recover jumptable at 0x00018002b7b4. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_1 + 0x20))(param_1);
  return;
}

