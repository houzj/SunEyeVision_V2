
undefined8 PF_M_SetGlobalscriptCallback(undefined8 param_1,undefined8 param_2)

{
  char cVar1;
  undefined8 uVar2;
  
                    /* 0x6a0750  6  PF_M_SetGlobalscriptCallback */
  if ((uRam00000001808f6ae8 & 1) == 0) {
    uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
    FUN_180602280();
    FUN_180745c88(&UNK_18075ed20);
  }
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,2,&UNK_1807ddbc8,&UNK_1807ddb30,0x782,param_1,param_2);
  }
  EnterCriticalSection(0x180976690);
  uRam0000000180976680 = param_1;
  uRam0000000180976688 = param_2;
  LeaveCriticalSection(0x180976690);
  return 0;
}

