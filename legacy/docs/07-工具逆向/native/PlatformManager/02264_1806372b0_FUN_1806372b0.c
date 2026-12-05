
undefined8 FUN_1806372b0(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  char cVar1;
  undefined8 uVar2;
  
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,2,&UNK_1807cbab0,&UNK_1807e3450,0x1e3b);
  }
  FUN_180742e40(param_1 + 0x7fc70);
  *(undefined8 *)(param_1 + 0x7fc60) = param_2;
  *(undefined8 *)(param_1 + 0x7fc68) = param_3;
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,2,&UNK_1807cbb78,&UNK_1807e3450,0x1e3f);
  }
  FUN_180742da0(param_1 + 0x7fc70);
  return 0;
}

