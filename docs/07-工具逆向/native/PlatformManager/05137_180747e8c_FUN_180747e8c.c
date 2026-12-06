
undefined * FUN_180747e8c(undefined8 param_1,longlong param_2)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  
  cVar1 = FUN_18057a5b0(4);
  if (cVar1 != '\0') {
    puVar2 = (undefined8 *)FUN_1806ab720(param_2 + 0x58,*(undefined8 *)(param_2 + 0x48));
    if (0xf < (ulonglong)puVar2[3]) {
      puVar2 = (undefined8 *)*puVar2;
    }
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,4,&UNK_1807ca9e8,&UNK_1807ca988,0x340,puVar2);
    if (0xf < *(ulonglong *)(param_2 + 0x70)) {
      __3_YAXPEAX_Z(*(undefined8 *)(param_2 + 0x58));
    }
  }
  if (*(longlong *)(param_2 + 0x40) != 0) {
    fclose();
  }
  return &UNK_18058e403;
}

