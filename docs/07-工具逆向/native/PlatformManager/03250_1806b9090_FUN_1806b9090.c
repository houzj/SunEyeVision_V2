
void FUN_1806b9090(longlong *param_1,int param_2,int param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  longlong lVar2;
  longlong lVar3;
  undefined4 uVar4;
  
  lVar3 = (longlong)param_3;
  uVar4 = 0;
  if (0 < param_3) {
    lVar2 = (longlong)param_2 * 8;
    do {
      if ((*param_1 == 0) &&
         (puVar1 = *(undefined8 **)(param_1[2] + 8 + lVar2), puVar1 != (undefined8 *)0x0)) {
        (**(code **)*puVar1)(puVar1,1);
      }
      lVar2 = lVar2 + 8;
      lVar3 = lVar3 + -1;
    } while (lVar3 != 0);
  }
  if (0 < param_3) {
    FUN_1806f5540(param_1,param_2,param_3,param_4,uVar4);
  }
  return;
}

