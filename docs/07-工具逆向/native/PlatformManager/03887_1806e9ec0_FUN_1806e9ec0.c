
ulonglong FUN_1806e9ec0(longlong param_1,longlong param_2,longlong param_3,int param_4)

{
  longlong lVar1;
  ulonglong uVar2;
  undefined4 uVar3;
  
  uVar3 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_1806ebf50(*(longlong *)(param_1 + 8),param_3,&UNK_180768be0,&UNK_180768940,0);
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_1806ebf50(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768be0,&UNK_1807689c8,uVar3);
  }
  if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 6) {
    FUN_1806ec040(*(undefined8 *)(param_1 + 8),param_3,&UNK_180768be0,6);
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    uVar2 = FUN_180730940(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),param_4
                         );
    return uVar2;
  }
  lVar1 = FUN_1806e6490(param_1,param_2,param_3);
  return (ulonglong)*(uint *)(*(longlong *)(lVar1 + 8) + 8 + (longlong)param_4 * 4);
}

