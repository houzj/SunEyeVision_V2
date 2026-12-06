
ulonglong PF_M_SetRunResultCallback(undefined8 param_1,undefined8 param_2)

{
  char cVar1;
  undefined8 uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  
                    /* 0x6a0180  9  PF_M_SetRunResultCallback */
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,2,&UNK_1807dbc40,&UNK_1807dbc60,0x2526);
  }
  uVar3 = FUN_18063c2a0(0x1808f6a90,param_1,param_2);
  uVar4 = uVar3;
  if (((int)uVar3 != 0) && (cVar1 = FUN_18057a5b0(4), uVar4 = uVar3 & 0xffffffff, cVar1 != '\0')) {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,4,&UNK_1807dbd38,&UNK_1807dbc60,0x252a,(int)uVar3);
  }
  return uVar4;
}

