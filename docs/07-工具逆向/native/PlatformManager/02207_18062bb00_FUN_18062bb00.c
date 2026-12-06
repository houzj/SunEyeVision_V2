
undefined8 FUN_18062bb00(undefined8 param_1,undefined8 param_2,longlong param_3)

{
  char cVar1;
  undefined8 uVar2;
  bool bVar3;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  bVar3 = cRam00000001808f6938 != '\0';
  _snprintf(param_2,param_3 + -1,&UNK_1807d7d24,bVar3);
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,2,&UNK_1807e20f8,&UNK_1807e1fd8,0x17d6,bVar3,uVar4);
  }
  return 0;
}

