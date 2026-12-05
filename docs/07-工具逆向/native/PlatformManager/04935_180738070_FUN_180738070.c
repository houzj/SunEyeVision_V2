
undefined8 FUN_180738070(longlong *param_1,longlong param_2,uint param_3)

{
  longlong *plVar1;
  longlong lVar2;
  longlong *plVar3;
  undefined1 *puVar4;
  undefined1 *puVar5;
  uint uVar6;
  ulonglong uVar7;
  
  if (param_1 == (longlong *)0x0) {
    return 0xffffff98;
  }
  if (param_1[1] == 0) {
    lVar2 = FUN_180738140();
    param_1[1] = lVar2;
    *param_1 = lVar2;
    if (lVar2 == 0) {
      return 0xffffff98;
    }
  }
  plVar1 = (longlong *)param_1[1];
  do {
    if (param_3 == 0) {
      return 0;
    }
    plVar3 = plVar1;
    if ((int)plVar1[1] == 0) {
      plVar3 = (longlong *)FUN_180738140();
      *plVar1 = (longlong)plVar3;
      if (plVar3 == (longlong *)0x0) {
        return 0xffffff98;
      }
      param_1[1] = (longlong)plVar3;
    }
    uVar6 = param_3;
    if (*(uint *)(plVar3 + 1) < param_3) {
      uVar6 = *(uint *)(plVar3 + 1);
    }
    puVar4 = (undefined1 *)((ulonglong)*(uint *)((longlong)plVar3 + 0xc) + 0x14 + (longlong)plVar3);
    if (uVar6 != 0) {
      uVar7 = (ulonglong)uVar6;
      puVar5 = puVar4;
      do {
        *puVar5 = puVar5[param_2 - (longlong)puVar4];
        uVar7 = uVar7 - 1;
        puVar5 = puVar5 + 1;
      } while (uVar7 != 0);
    }
    *(int *)((longlong)plVar3 + 0xc) = *(int *)((longlong)plVar3 + 0xc) + uVar6;
    *(uint *)(plVar3 + 1) = (int)plVar3[1] - uVar6;
    param_2 = param_2 + (ulonglong)uVar6;
    param_3 = param_3 - uVar6;
    plVar1 = plVar3;
  } while( true );
}

