
void FUN_1806ed060(longlong param_1,longlong param_2,longlong param_3,int param_4,longlong param_5)

{
  longlong lVar1;
  undefined4 uVar2;
  
  uVar2 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_1806ebf50(*(longlong *)(param_1 + 8),param_3,&UNK_180768d28,&UNK_180768940,0);
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768d28,&UNK_1807689c8,uVar2);
  }
  if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 9) {
    FUN_1806ec040(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768d28,9);
  }
  if (*(char *)(param_3 + 0x44) == '\0') {
    lVar1 = func_0x0001806e6830(param_1,param_2,param_3);
    lVar1 = *(longlong *)(*(longlong *)(lVar1 + 0x10) + 8 + (longlong)param_4 * 8);
    if (lVar1 == param_5) {
      return;
    }
  }
  else {
    lVar1 = FUN_180731df0(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),param_4
                         );
  }
  FUN_180577f30(lVar1,param_5,0,0xffffffffffffffff);
  return;
}

