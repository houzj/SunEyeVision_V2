
undefined4 FUN_180637390(longlong param_1,longlong param_2,longlong param_3)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  undefined8 in_stack_ffffffffffffffe0;
  longlong lVar4;
  undefined4 uVar5;
  undefined8 uVar6;
  
  uVar5 = (undefined4)((ulonglong)in_stack_ffffffffffffffe0 >> 0x20);
  uVar6 = 0xfffffffffffffffe;
  if ((param_2 == 0) || (param_3 == 0)) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807e3400,&UNK_1807e3428,0x1e48);
    }
    uVar2 = 0xe0000001;
  }
  else {
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    if ((lRam0000000180879480 == 0) || (*(char *)(lRam0000000180879480 + 0x170) == '\0')) {
      FUN_180742ce0(param_1 + 0x7fc70);
      if (*(longlong *)(param_1 + 0x7fc60) == 0) {
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 != '\0') {
          uVar6 = FUN_18057a310();
          FUN_18057a4b0(uVar6,4,&UNK_1807e33d8,&UNK_1807e3428,0x1e55);
        }
        uVar2 = 0;
      }
      else {
        cVar1 = FUN_18057a5b0(0);
        if (cVar1 != '\0') {
          uVar3 = FUN_18057a310();
          lVar4 = param_2;
          FUN_18057a4b0(uVar3,0,&UNK_1807e3500,&UNK_1807e3428,0x1e58,param_2,uVar6);
          uVar5 = (undefined4)((ulonglong)lVar4 >> 0x20);
        }
        uVar2 = (**(code **)(param_1 + 0x7fc60))(param_2,param_3,*(undefined8 *)(param_1 + 0x7fc68))
        ;
        cVar1 = FUN_18057a5b0(0);
        if (cVar1 != '\0') {
          uVar6 = FUN_18057a310();
          FUN_18057a4b0(uVar6,0,&UNK_1807e34d0,&UNK_1807e3428,0x1e5a,CONCAT44(uVar5,uVar2));
        }
      }
      FUN_180742da0(param_1 + 0x7fc70);
    }
    else {
      uVar2 = 0;
    }
  }
  return uVar2;
}

