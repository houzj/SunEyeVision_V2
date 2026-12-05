
void FUN_180081950(longlong *param_1)

{
  longlong lVar1;
  longlong *plVar2;
  undefined8 *puVar3;
  longlong lVar4;
  
  lVar4 = *param_1;
  if (lVar4 != 0) {
    lVar1 = param_1[1];
    if (lVar4 != lVar1) {
      puVar3 = (undefined8 *)(lVar4 + 0x28);
      do {
        plVar2 = (longlong *)*puVar3;
        if (plVar2 != (longlong *)0x0) {
          (**(code **)(*plVar2 + 0x20))(plVar2,plVar2 != puVar3 + -3);
          *puVar3 = 0;
        }
        lVar4 = lVar4 + 0x30;
        puVar3 = puVar3 + 6;
      } while (lVar4 != lVar1);
    }
    operator_delete((void *)*param_1);
    *param_1 = 0;
    param_1[1] = 0;
    param_1[2] = 0;
  }
  return;
}

