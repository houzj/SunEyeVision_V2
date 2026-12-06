
undefined8 FUN_180631510(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  char cVar1;
  undefined8 uVar2;
  
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,2,&UNK_1807cbab0,&UNK_1807e2c70,0x1bf6);
  }
  FUN_180742e40(param_1 + 0x7fc58);
  *(undefined8 *)(param_1 + 0x7fc48) = param_2;
  *(undefined8 *)(param_1 + 0x7fc50) = param_3;
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,2,&UNK_1807cbb78,&UNK_1807e2c70,0x1bfa);
  }
  FUN_180742da0(param_1 + 0x7fc58);
  return 0;
}

