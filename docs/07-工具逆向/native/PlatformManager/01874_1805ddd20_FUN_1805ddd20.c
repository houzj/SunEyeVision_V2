
void FUN_1805ddd20(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  longlong lVar2;
  char cVar3;
  undefined8 *puVar4;
  longlong lVar5;
  longlong *plVar6;
  longlong *plVar7;
  undefined8 *puVar8;
  undefined8 **ppuVar9;
  longlong *plVar10;
  undefined8 *puStack_50;
  undefined8 uStack_48;
  
  uStack_48 = 0;
  puVar8 = (undefined8 *)FUN_1805a18b0(param_1,0,0,param_4,0xfffffffffffffffe);
  lVar1 = param_1 + 0x7d3c0;
  puStack_50 = puVar8;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  plVar10 = (longlong *)**(longlong **)(param_1 + 0x7d3e8);
  if (plVar10 != *(longlong **)(param_1 + 0x7d3e8)) {
    do {
      if (plVar10[5] != 0) {
        puVar4 = (undefined8 *)*puVar8;
        *puVar8 = puVar8;
        puVar8[1] = puVar8;
        uStack_48 = 0;
        while (puVar4 != puVar8) {
          puVar4 = (undefined8 *)*puVar4;
          __3_YAXPEAX_Z();
        }
        lVar5 = plVar10[5];
        lVar2 = lVar5 + 0x238;
        if (lVar2 != 0) {
          EnterCriticalSection(lVar2);
        }
        ppuVar9 = (undefined8 **)(lVar5 + 0x228);
        if (&puStack_50 != ppuVar9) {
          puVar8 = *ppuVar9;
          FUN_1805a2030(&puStack_50,*puVar8,puVar8);
          puVar8 = puStack_50;
        }
        if (lVar2 != 0) {
          LeaveCriticalSection(lVar2);
        }
        ppuVar9 = (undefined8 **)FUN_18059f550(param_2,plVar10 + 4);
        if (ppuVar9 != &puStack_50) {
          FUN_1805a2030(ppuVar9,*puVar8,puVar8);
        }
      }
      if (*(char *)((longlong)plVar10 + 0x19) == '\0') {
        plVar6 = (longlong *)plVar10[2];
        if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
          cVar3 = *(char *)(*plVar6 + 0x19);
          plVar10 = plVar6;
          plVar6 = (longlong *)*plVar6;
          while (cVar3 == '\0') {
            cVar3 = *(char *)(*plVar6 + 0x19);
            plVar10 = plVar6;
            plVar6 = (longlong *)*plVar6;
          }
        }
        else {
          cVar3 = *(char *)(plVar10[1] + 0x19);
          plVar7 = (longlong *)plVar10[1];
          plVar6 = plVar10;
          while ((plVar10 = plVar7, cVar3 == '\0' && (plVar6 == (longlong *)plVar10[2]))) {
            cVar3 = *(char *)(plVar10[1] + 0x19);
            plVar7 = (longlong *)plVar10[1];
            plVar6 = plVar10;
          }
        }
      }
    } while (plVar10 != *(longlong **)(param_1 + 0x7d3e8));
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  puVar4 = (undefined8 *)*puVar8;
  *puVar8 = puVar8;
  puVar8[1] = puVar8;
  while (puVar4 != puVar8) {
    puVar4 = (undefined8 *)*puVar4;
    __3_YAXPEAX_Z();
  }
                    /* WARNING: Could not recover jumptable at 0x0001805ddeeb. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(puVar8);
  return;
}

