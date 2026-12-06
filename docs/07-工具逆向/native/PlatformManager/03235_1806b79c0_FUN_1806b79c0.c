
longlong * FUN_1806b79c0(longlong *param_1,longlong *param_2,int *param_3)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  char cVar5;
  longlong lVar6;
  undefined8 uVar7;
  longlong *plVar8;
  longlong *plVar9;
  longlong *plVar10;
  longlong lVar11;
  
  if (param_1 != (longlong *)0x0) {
    *(undefined1 *)(param_1 + 9) = 1;
    EnterCriticalSection(param_1 + 4);
  }
  *param_2 = 8;
  lVar6 = (**(code **)(*param_1 + 0x28))(param_1);
  if (lVar6 == 0) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      FUN_18057a4b0(uVar7,4,&UNK_1807ed5d0,&UNK_1807edb50,0x2b2);
    }
    plVar10 = (longlong *)0xe0000003;
  }
  else {
    *param_2 = *param_2 + 4;
    plVar10 = (longlong *)0x0;
    plVar8 = plVar10;
    if (*(longlong *)(lVar6 + 0x28) != 0) {
      plVar8 = (longlong *)(*(longlong *)(lVar6 + 0x28) + 8);
    }
    while( true ) {
      plVar9 = (longlong *)(*(longlong *)(lVar6 + 0x28) + 8);
      if (*(longlong *)(lVar6 + 0x28) == 0) {
        plVar9 = plVar10;
      }
      if (plVar8 == plVar9 + *(int *)(lVar6 + 0x20)) break;
      *param_2 = *param_2 + 4;
      lVar11 = *param_2 + 4 + *(longlong *)(*(longlong *)(*plVar8 + 0x18) + 0x10);
      *param_2 = lVar11;
      *param_2 = *(longlong *)(*(longlong *)(*plVar8 + 0x20) + 0x10) + lVar11;
      *param_3 = *param_3 + 1;
      plVar8 = plVar8 + 1;
    }
    puVar1 = (undefined8 *)param_1[2];
    puVar2 = (undefined8 *)*puVar1;
    while (puVar2 != puVar1) {
      *param_2 = *param_2 + 4;
      lVar6 = puVar2[6] + *param_2 + 4;
      *param_2 = lVar6;
      *param_2 = *(longlong *)(puVar2[8] + 0x38) + lVar6;
      *param_3 = *param_3 + 1;
      if (*(char *)((longlong)puVar2 + 0x19) == '\0') {
        puVar3 = (undefined8 *)puVar2[2];
        if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
          cVar5 = *(char *)((longlong)*puVar3 + 0x19);
          puVar2 = puVar3;
          puVar3 = (undefined8 *)*puVar3;
          while (cVar5 == '\0') {
            cVar5 = *(char *)((longlong)*puVar3 + 0x19);
            puVar2 = puVar3;
            puVar3 = (undefined8 *)*puVar3;
          }
        }
        else {
          cVar5 = *(char *)((longlong)puVar2[1] + 0x19);
          puVar4 = (undefined8 *)puVar2[1];
          puVar3 = puVar2;
          while ((puVar2 = puVar4, cVar5 == '\0' && (puVar3 == (undefined8 *)puVar2[2]))) {
            cVar5 = *(char *)((longlong)puVar2[1] + 0x19);
            puVar4 = (undefined8 *)puVar2[1];
            puVar3 = puVar2;
          }
        }
      }
    }
  }
  LeaveCriticalSection(param_1 + 4);
  *(undefined1 *)(param_1 + 9) = 0;
  return plVar10;
}

