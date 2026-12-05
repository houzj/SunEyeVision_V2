
void FUN_180579520(undefined8 param_1,longlong param_2,undefined8 *param_3,int param_4,int param_5)

{
  undefined8 uVar1;
  undefined8 uVar2;
  longlong lVar3;
  longlong lVar4;
  undefined8 *puVar5;
  longlong lVar6;
  
  lVar6 = (longlong)param_5;
  lVar3 = 0;
  lVar4 = (longlong)param_4;
  if (0 < lVar6) {
    puVar5 = param_3;
    do {
      if (lVar4 <= lVar3) break;
      func_0x0001805797e0(*puVar5,*(undefined8 *)((param_2 - (longlong)param_3) + (longlong)puVar5))
      ;
      lVar3 = lVar3 + 1;
      puVar5 = puVar5 + 1;
    } while (lVar3 < lVar6);
  }
  if (lVar6 < lVar4) {
    puVar5 = (undefined8 *)(lVar6 * 8 + param_2);
    lVar4 = lVar4 - lVar6;
    do {
      uVar1 = *(undefined8 *)(((longlong)param_3 - param_2) + (longlong)puVar5);
      uVar2 = func_0x000180579510();
      func_0x0001805797e0(uVar1,uVar2);
      *puVar5 = uVar2;
      puVar5 = puVar5 + 1;
      lVar4 = lVar4 + -1;
    } while (lVar4 != 0);
  }
  return;
}

