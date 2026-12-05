
undefined8 FUN_180654df0(longlong *param_1,longlong param_2)

{
  char cVar1;
  undefined8 uVar2;
  
  if (param_2 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      FUN_18057a4b0(uVar2,4,&UNK_1807e6060,&UNK_1807e6038,0x198);
    }
    return 0xe0000001;
  }
  (**(code **)(*param_1 + 0x158))();
  return 0;
}

