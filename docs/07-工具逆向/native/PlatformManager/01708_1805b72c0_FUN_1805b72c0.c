
undefined8 FUN_1805b72c0(longlong param_1,undefined4 param_2)

{
  char cVar1;
  undefined8 uVar2;
  
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,2,&UNK_1807cffb0,&UNK_1807cff10,0x2fc);
  }
  FUN_1805b7200(param_1,1);
  *(undefined1 *)(param_1 + 0x2b0) = 1;
  *(undefined4 *)(param_1 + 0x78) = param_2;
  if ((uRam0000000180879578 & 1) == 0) {
    uRam0000000180879578 = uRam0000000180879578 | 1;
    FUN_1805a6e80();
    FUN_180745c88(&UNK_18075e9f0);
  }
  if (lRam0000000180879478 != 0) {
    SetEvent();
  }
  cVar1 = FUN_18057a5b0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18057a310();
    FUN_18057a4b0(uVar2,2,&UNK_1807cffe0,&UNK_1807cff10,0x305);
  }
  return 0;
}

