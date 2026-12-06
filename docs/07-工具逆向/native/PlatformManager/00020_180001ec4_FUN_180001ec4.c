
undefined8 FUN_180001ec4(longlong param_1)

{
  char cVar1;
  undefined8 uVar2;
  undefined *puVar3;
  
  if (param_1 == 0) {
    uVar2 = 0;
  }
  else {
    cVar1 = *(char *)(param_1 + 0x18);
    if (cVar1 == '\0') {
      puVar3 = &UNK_180776680;
    }
    else if (cVar1 == '\x01') {
      puVar3 = &UNK_180776678;
    }
    else {
      if (cVar1 != '\x02') {
        if (cVar1 == '\x03') {
          uVar2 = FUN_180001320(param_1);
          return uVar2;
        }
        if (cVar1 == '\x04') {
          uVar2 = func_0x0001800018c8(param_1);
          return uVar2;
        }
        if (cVar1 == '\x05') {
          uVar2 = FUN_1800019b0(param_1);
          return uVar2;
        }
        if (cVar1 != '\x06') {
          return 0;
        }
        uVar2 = FUN_180002098(param_1);
        return uVar2;
      }
      puVar3 = &UNK_180776688;
    }
    uVar2 = FUN_1800010d8(puVar3);
  }
  return uVar2;
}

