
undefined8 FUN_180630440(undefined8 param_1,undefined8 param_2,longlong param_3)

{
  char cVar1;
  char cVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  if ((uRam0000000180879578 & 1) == 0) {
    uRam0000000180879578 = uRam0000000180879578 | 1;
    FUN_1805a6e80();
    FUN_180745c88(&UNK_18075e9f0);
  }
  cVar1 = cRam000000018087955a;
  _snprintf(param_2,param_3 + -1,&UNK_1807d7d24,cRam000000018087955a != '\0');
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,2,&UNK_1807e2a70,&UNK_1807e2a88,0x1b28,cVar1,uVar4);
  }
  return 0;
}

