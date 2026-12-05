
undefined * FUN_180747f4c(undefined8 param_1,longlong param_2)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  
  cVar1 = FUN_18057a5b0(4);
  if (cVar1 != '\0') {
    puVar2 = (undefined8 *)FUN_1806ab720(param_2 + 0x68,*(undefined8 *)(param_2 + 0x50));
    if (0xf < (ulonglong)puVar2[3]) {
      puVar2 = (undefined8 *)*puVar2;
    }
    uVar3 = FUN_18057a310();
    FUN_18057a4b0(uVar3,4,&UNK_1807cab48,&UNK_1807caa40,0x392,puVar2,*(undefined8 *)(param_2 + 0x40)
                 );
    if (0xf < *(ulonglong *)(param_2 + 0x80)) {
      __3_YAXPEAX_Z(*(undefined8 *)(param_2 + 0x68));
    }
  }
  fclose(*(undefined8 *)(param_2 + 0x58));
  if (*(longlong *)(param_2 + 0x48) != 0) {
    ___V_YAXPEAX_Z();
  }
  return &UNK_18058e6ff;
}

