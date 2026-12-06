
undefined8 FUN_1805bbf90(longlong *param_1)

{
  char cVar1;
  undefined8 uVar2;
  
  cVar1 = (**(code **)(*param_1 + 0x58))(param_1,0);
  if (cVar1 == '\0') {
    uVar2 = 0xe0000007;
  }
  else {
    cVar1 = FUN_18057a5b0(2);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      FUN_18057a4b0(uVar2,2,&UNK_1807d0e10,&UNK_1807d0de8,0x76d);
    }
    *(undefined1 *)((longlong)param_1 + 0x7d) = 1;
    *(undefined1 *)(param_1 + 0x49) = 1;
    *(undefined1 *)((longlong)param_1 + 0xec) = 1;
    *(undefined1 *)((longlong)param_1 + 0x289) = 1;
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
      FUN_18057a4b0(uVar2,2,&UNK_1807d0ed0,&UNK_1807d0de8,0x785);
    }
    uVar2 = 0;
  }
  return uVar2;
}

