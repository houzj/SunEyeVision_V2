
undefined8 FUN_180655360(longlong param_1,undefined4 param_2)

{
  char cVar1;
  undefined8 uVar2;
  
  cVar1 = FUN_18057a5b0(1);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,1,&UNK_1807e5fd0,&UNK_1807e5fa8,0x1e6,*(undefined4 *)(param_1 + 0x1a0),
                  param_2);
  }
  *(undefined4 *)(param_1 + 0x1a0) = param_2;
  return 0;
}

