
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18063c0c0(longlong *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
                  undefined8 param_5,undefined8 param_6)

{
  char cVar1;
  code *pcVar2;
  undefined8 uVar3;
  undefined1 auStack_98 [32];
  undefined8 uStack_78;
  undefined8 *puStack_70;
  undefined8 uStack_68;
  undefined8 auStack_60 [3];
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  pcVar2 = (code *)param_1[1];
  if (pcVar2 == (code *)0x0) {
    if (*param_1 != 0) {
      pcVar2 = (code *)GetProcAddress(*param_1,&UNK_1807e3ba8);
    }
    param_1[1] = (longlong)pcVar2;
    if (pcVar2 == (code *)0x0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        puStack_70 = (undefined8 *)FUN_18063bb80(auStack_60);
        if (0xf < (ulonglong)puStack_70[3]) {
          puStack_70 = (undefined8 *)*puStack_70;
        }
        uVar3 = FUN_18057a310();
        uStack_78 = CONCAT44(uStack_78._4_4_,99);
        FUN_18057a4b0(uVar3,4,&UNK_1807e3b88,&UNK_1807e3bc8);
        if (0xf < uStack_48) {
          __3_YAXPEAX_Z(auStack_60[0]);
        }
      }
      goto code_r0x00018063c1aa;
    }
  }
  uStack_78 = param_6;
  (*pcVar2)(param_2,param_3,param_4,param_5);
code_r0x00018063c1aa:
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_98);
  return;
}

