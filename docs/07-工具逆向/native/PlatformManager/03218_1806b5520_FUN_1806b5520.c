
void FUN_1806b5520(longlong *param_1,undefined8 *param_2)

{
  longlong *plVar1;
  int iVar2;
  longlong lVar3;
  ulonglong uVar4;
  char cVar5;
  uint uVar6;
  longlong lVar7;
  undefined8 uVar8;
  longlong *plVar9;
  undefined8 *puVar10;
  longlong *plVar11;
  ulonglong uVar12;
  ulonglong uVar13;
  longlong *plVar14;
  
  plVar1 = param_1 + 4;
  if (plVar1 != (longlong *)0x0) {
    EnterCriticalSection(plVar1);
  }
  lVar7 = (**(code **)(*param_1 + 0x28))(param_1);
  if (lVar7 == 0) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar8 = FUN_18057a310();
      FUN_18057a4b0(uVar8,4,&UNK_1807ed5d0,&UNK_1807ed638,0x87);
    }
  }
  else {
    lVar3 = *(longlong *)(lVar7 + 0x28);
    plVar14 = (longlong *)0x0;
    plVar11 = (longlong *)(lVar3 + 8);
    if (lVar3 == 0) {
      plVar11 = plVar14;
    }
    iVar2 = *(int *)(lVar7 + 0x20);
    while( true ) {
      plVar9 = (longlong *)(lVar3 + 8);
      if (lVar3 == 0) {
        plVar9 = plVar14;
      }
      if (plVar11 == plVar9 + iVar2) goto code_r0x0001806b56cf;
      plVar9 = *(longlong **)(*plVar11 + 0x18);
      uVar12 = plVar9[2];
      if (0xf < (ulonglong)plVar9[3]) {
        plVar9 = (longlong *)*plVar9;
      }
      uVar4 = param_2[2];
      puVar10 = param_2;
      if (0xf < (ulonglong)param_2[3]) {
        puVar10 = (undefined8 *)*param_2;
      }
      uVar13 = uVar12;
      if (uVar4 < uVar12) {
        uVar13 = uVar4;
      }
      if (uVar13 == 0) {
        uVar6 = 0;
      }
      else {
        uVar6 = func_0x00018074660a(puVar10,plVar9);
      }
      if (uVar6 == 0) {
        if (uVar4 < uVar12) {
          uVar6 = 0xffffffff;
        }
        else {
          uVar6 = (uint)(uVar4 != uVar12);
        }
      }
      if (uVar6 == 0) break;
      plVar11 = plVar11 + 1;
    }
    plVar9 = (longlong *)(lVar3 + 8);
    if (lVar3 == 0) {
      plVar9 = plVar14;
    }
    uVar12 = (longlong)plVar11 - (longlong)plVar9 >> 3;
    if (lVar3 != 0) {
      plVar14 = (longlong *)(lVar3 + 8);
    }
    FUN_1806b9090(lVar7 + 0x18,uVar12 & 0xffffffff,
                  (int)((longlong)plVar11 + (8 - (longlong)plVar14) >> 3) - (int)uVar12);
    cVar5 = FUN_18057a5b0(2);
    if (cVar5 != '\0') {
      if (0xf < (ulonglong)param_2[3]) {
        param_2 = (undefined8 *)*param_2;
      }
      uVar8 = FUN_18057a310();
      FUN_18057a4b0(uVar8,2,&UNK_1807ed620,&UNK_1807ed638,0x92,param_2);
    }
  }
code_r0x0001806b56cf:
  if (plVar1 != (longlong *)0x0) {
    LeaveCriticalSection(plVar1);
  }
  return;
}

