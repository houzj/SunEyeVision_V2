
undefined8 PF_M_SetReportModuleDataCallback(undefined8 param_1,undefined8 param_2)

{
  char cVar1;
  undefined8 uVar2;
  
                    /* 0x6a07a0  8  PF_M_SetReportModuleDataCallback */
  if ((uRam00000001808f6ae8 & 1) == 0) {
    uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
    FUN_180602280();
    FUN_180745c88(&UNK_18075ed20);
  }
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,2,&UNK_1807cbab0,&UNK_1807e3450,0x1e3b);
  }
  FUN_180742e40(0x180976760);
  uRam0000000180976750 = param_1;
  uRam0000000180976758 = param_2;
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,2,&UNK_1807cbb78,&UNK_1807e3450,0x1e3f);
  }
  FUN_180742da0(0x180976760);
  return 0;
}

