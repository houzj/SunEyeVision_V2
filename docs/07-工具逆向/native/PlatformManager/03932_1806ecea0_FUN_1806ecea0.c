
void FUN_1806ecea0(longlong param_1,longlong param_2,longlong param_3,int param_4,undefined4 param_5
                  )

{
  longlong lVar1;
  undefined4 uVar2;
  
  uVar2 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_1806ebf50(*(longlong *)(param_1 + 8),param_3,&UNK_180768a78,&UNK_180768940,0);
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768a78,&UNK_1807689c8,uVar2);
  }
  if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 1) {
    FUN_1806ec040(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768a78,1);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    FUN_180734790(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),param_4,param_5
                 );
    return;
  }
  lVar1 = func_0x0001806e6830(param_1,param_2,param_3);
  *(undefined4 *)(*(longlong *)(lVar1 + 8) + 8 + (longlong)param_4 * 4) = param_5;
  return;
}

