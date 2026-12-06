
void FUN_1806fe490(longlong param_1,longlong param_2,longlong param_3)

{
  char cVar1;
  undefined8 *puVar2;
  longlong lVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong lVar6;
  longlong *plVar7;
  undefined1 auStackX_8 [8];
  undefined1 auStack_28 [32];
  
  puVar2 = *(undefined8 **)(param_2 + param_3 * 8);
  plVar7 = *(longlong **)*puVar2;
  do {
    lVar3 = plVar7[4];
    lVar6 = FUN_1806fa5a0(param_1,lVar3);
    FUN_1806fca60(param_1,auStack_28,
                  *(longlong *)(param_1 + 0x10) + lVar6 & *(longlong *)(param_1 + 8) - 1U,lVar3);
    if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
      plVar4 = (longlong *)plVar7[2];
      if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
        cVar1 = *(char *)(*plVar4 + 0x19);
        plVar7 = plVar4;
        plVar4 = (longlong *)*plVar4;
        while (cVar1 == '\0') {
          cVar1 = *(char *)(*plVar4 + 0x19);
          plVar7 = plVar4;
          plVar4 = (longlong *)*plVar4;
        }
      }
      else {
        cVar1 = *(char *)(plVar7[1] + 0x19);
        plVar5 = (longlong *)plVar7[1];
        plVar4 = plVar7;
        while ((plVar7 = plVar5, cVar1 == '\0' && (plVar4 == (longlong *)plVar7[2]))) {
          cVar1 = *(char *)(plVar7[1] + 0x19);
          plVar5 = (longlong *)plVar7[1];
          plVar4 = plVar7;
        }
      }
    }
  } while (plVar7 != (longlong *)*puVar2);
  lVar3 = *(longlong *)(param_1 + 0x28);
  FUN_1806ff730(puVar2,auStackX_8,*(undefined8 *)*puVar2,(undefined8 *)*puVar2);
  if (puVar2[2] == 0) {
    free(*puVar2);
  }
  if (lVar3 == 0) {
    free(puVar2);
  }
  return;
}

