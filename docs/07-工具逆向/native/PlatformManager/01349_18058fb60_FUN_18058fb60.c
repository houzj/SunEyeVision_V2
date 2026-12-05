
int FUN_18058fb60(int param_1,int param_2,int param_3)

{
  char cVar1;
  undefined8 uVar2;
  undefined *puVar3;
  undefined4 uVar4;
  
  if (param_2 == 1) {
    if (param_1 == 0x19) {
      return param_3 + 14000;
    }
    if (param_1 == 0x1a) {
      return param_3 + 16000;
    }
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 == '\0') {
      return -1;
    }
    uVar2 = FUN_18057a310();
    uVar4 = 0x7fd;
    puVar3 = &UNK_1807caed8;
    param_2 = param_1;
  }
  else {
    if (param_2 == 0x14) {
      if (999 < param_3 - 21000U) {
        if (param_1 == 0x19) {
          return param_3 + 4000;
        }
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 == '\0') {
          return -1;
        }
        uVar2 = FUN_18057a310();
        FUN_18057a4b0(uVar2,4,&UNK_1807caf70,&UNK_1807caeb8,0x815,param_3,param_1);
        return -1;
      }
      if (param_1 == 0x19) {
        return param_3 + 10000;
      }
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 == '\0') {
        return -1;
      }
      uVar2 = FUN_18057a310();
      FUN_18057a4b0(uVar2,4,&UNK_1807caf20,&UNK_1807caeb8,0x80a,param_3,param_1);
      return -1;
    }
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 == '\0') {
      return -1;
    }
    uVar2 = FUN_18057a310();
    uVar4 = 0x81b;
    puVar3 = &UNK_1807cafb8;
  }
  FUN_18057a4b0(uVar2,4,puVar3,&UNK_1807caeb8,uVar4,param_2);
  return -1;
}

