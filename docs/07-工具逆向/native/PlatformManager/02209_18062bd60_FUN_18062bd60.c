
undefined8 FUN_18062bd60(undefined8 param_1,undefined8 param_2,longlong param_3)

{
  undefined4 uVar1;
  char cVar2;
  undefined8 uVar3;
  
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  uVar1 = uRam00000001808f6a50;
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  _snprintf(param_2,param_3 + -1,&UNK_1807e2088,uRam00000001808f6934,uVar1);
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,2,&UNK_1807e2170,&UNK_1807e2180,0x17fc,param_2);
  }
  return 0;
}

