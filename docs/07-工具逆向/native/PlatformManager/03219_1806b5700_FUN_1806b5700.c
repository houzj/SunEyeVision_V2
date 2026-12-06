
void FUN_1806b5700(longlong *param_1,undefined8 *param_2,char param_3)

{
  longlong *plVar1;
  char cVar2;
  longlong lVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  longlong *plVar8;
  ulonglong uVar9;
  longlong *plVar10;
  
  if (param_3 == '\0') {
    FUN_1806b5520();
  }
  else {
    plVar1 = param_1 + 4;
    if (plVar1 != (longlong *)0x0) {
      EnterCriticalSection(plVar1);
    }
    lVar3 = (**(code **)(*param_1 + 0x28))();
    if (lVar3 != 0) {
      plVar8 = *(longlong **)(lVar3 + 0x28);
      if (plVar8 == (longlong *)0x0) goto code_r0x0001806b57b0;
      do {
        plVar8 = plVar8 + 1;
code_r0x0001806b57b0:
        while( true ) {
          if (*(longlong *)(lVar3 + 0x28) == 0) {
            lVar5 = 0;
          }
          else {
            lVar5 = *(longlong *)(lVar3 + 0x28) + 8;
          }
          if (plVar8 == (longlong *)(lVar5 + (longlong)*(int *)(lVar3 + 0x20) * 8))
          goto code_r0x0001806b58aa;
          puVar7 = param_2;
          if (0xf < (ulonglong)param_2[3]) {
            puVar7 = (undefined8 *)*param_2;
          }
          lVar5 = FUN_1805820d0(*(undefined8 *)(*plVar8 + 0x18),puVar7,0,param_2[2]);
          if (lVar5 == -1) break;
          cVar2 = FUN_18057a5b0(2);
          if (cVar2 != '\0') {
            plVar10 = *(longlong **)(*plVar8 + 0x18);
            if (0xf < (ulonglong)plVar10[3]) {
              plVar10 = (longlong *)*plVar10;
            }
            uVar4 = func_0x000180577f10(param_2);
            uVar6 = FUN_18057a310();
            FUN_18057a4b0(uVar6,2,&UNK_1807ed830,&UNK_1807ed868,0xaf,uVar4,plVar10);
          }
          if (*(longlong *)(lVar3 + 0x28) == 0) {
            lVar5 = 0;
          }
          else {
            lVar5 = *(longlong *)(lVar3 + 0x28) + 8;
          }
          uVar9 = (longlong)plVar8 - lVar5 >> 3;
          FUN_1806b9090(lVar3 + 0x18,uVar9 & 0xffffffff);
          lVar5 = *(longlong *)(lVar3 + 0x28);
          if (lVar5 != 0) {
            lVar5 = lVar5 + 8;
          }
          plVar8 = (longlong *)(lVar5 + (longlong)(int)uVar9 * 8);
        }
      } while( true );
    }
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,4,&UNK_1807ed5d0,&UNK_1807ed868,0xa5);
    }
code_r0x0001806b58aa:
    if (plVar1 != (longlong *)0x0) {
      LeaveCriticalSection(plVar1);
    }
  }
  return;
}

