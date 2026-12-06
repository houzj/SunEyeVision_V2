
undefined8 FUN_1805f0ce0(longlong param_1,undefined4 param_2,longlong *param_3,longlong *param_4)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  
  plVar3 = *(longlong **)*param_3;
  if (plVar3 != (longlong *)*param_3) {
    do {
      if (0x3e6 < (int)plVar3[3] - 10000U) {
        FUN_1805df790(param_1,*(undefined4 *)((longlong)plVar3 + 0x24));
      }
      FUN_180698490(param_1 + 0x7d490,*(undefined4 *)((longlong)plVar3 + 0x24));
      plVar3 = (longlong *)*plVar3;
    } while (plVar3 != (longlong *)*param_3);
  }
  puVar1 = (undefined8 *)*param_4;
  for (puVar2 = (undefined8 *)*puVar1; puVar2 != puVar1; puVar2 = (undefined8 *)*puVar2) {
    FUN_1805df790(param_1,*(undefined4 *)(puVar2 + 2));
  }
  FUN_1805dc690(param_1,param_2,1);
  return 0;
}

