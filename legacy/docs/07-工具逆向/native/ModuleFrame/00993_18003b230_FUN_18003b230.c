
void FUN_18003b230(undefined1 *param_1,longlong param_2,undefined1 *param_3)

{
  undefined1 uVar1;
  undefined1 *puVar2;
  undefined1 *puVar3;
  undefined1 *puVar4;
  undefined1 *puVar5;
  undefined1 *puVar6;
  undefined1 *puVar7;
  undefined1 *puVar8;
  undefined1 *puVar9;
  
  puVar7 = (undefined1 *)(param_2 - (longlong)param_1);
  puVar8 = puVar7;
  puVar5 = param_3 + -(longlong)param_1;
  while (puVar2 = puVar8, puVar2 != (undefined1 *)0x0) {
    puVar8 = (undefined1 *)((longlong)puVar5 % (longlong)puVar2);
    puVar5 = puVar2;
  }
  if (((longlong)puVar5 < (longlong)(param_3 + -(longlong)param_1)) && (0 < (longlong)puVar5)) {
    puVar8 = puVar5 + (longlong)param_1;
    do {
      puVar2 = puVar8 + (longlong)puVar7;
      if (puVar8 + (longlong)puVar7 == param_3) {
        puVar2 = param_1;
      }
      puVar6 = (undefined1 *)-(longlong)puVar2;
      puVar9 = puVar8;
      do {
        puVar3 = puVar2;
        uVar1 = *puVar9;
        *puVar9 = *puVar3;
        *puVar3 = uVar1;
        if ((longlong)puVar7 < (longlong)(param_3 + (longlong)puVar6)) {
          puVar6 = puVar6 + -(longlong)puVar7;
          puVar4 = puVar7;
        }
        else {
          puVar4 = param_1 + ((longlong)puVar7 - (longlong)param_3);
          puVar6 = param_3 + (longlong)(puVar6 + (-(longlong)puVar7 - (longlong)param_1));
        }
        puVar2 = puVar3 + (longlong)puVar4;
        puVar9 = puVar3;
      } while (puVar3 + (longlong)puVar4 != puVar8);
      puVar8 = puVar8 + -1;
      puVar5 = puVar5 + -1;
    } while (puVar5 != (undefined1 *)0x0);
  }
  return;
}

