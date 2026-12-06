
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806a3680(longlong param_1,longlong param_2)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  longlong lVar4;
  undefined1 auStack_78 [32];
  undefined4 uStack_58;
  undefined8 *puStack_50;
  longlong lStack_48;
  undefined8 uStack_38;
  undefined8 auStack_30 [3];
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  if (param_2 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      uStack_58 = 0x7a;
      FUN_18057a4b0(uVar3,4,&UNK_1807eb470,&UNK_1807eb448);
    }
  }
  else {
    cVar1 = FUN_18057a5b0(1);
    if (cVar1 != '\0') {
      puStack_50 = (undefined8 *)
                   (**(code **)(*(longlong *)(param_1 + -0x218) + 0x100))
                             ((longlong *)(param_1 + -0x218),auStack_30);
      if (0xf < (ulonglong)puStack_50[3]) {
        puStack_50 = (undefined8 *)*puStack_50;
      }
      uVar3 = FUN_18057a310();
      uStack_58 = 0x7e;
      lStack_48 = param_2;
      FUN_18057a4b0(uVar3,1,&UNK_1807eb3f8,&UNK_1807eb448);
      if (0xf < uStack_18) {
        __3_YAXPEAX_Z(auStack_30[0]);
      }
    }
    lVar4 = -1;
    do {
      lVar4 = lVar4 + 1;
    } while (*(char *)(param_2 + lVar4) != '\0');
    iVar2 = (**(code **)(*(longlong *)(param_1 + -0x218) + 0xf8))
                      ((longlong *)(param_1 + -0x218),param_2);
    if ((iVar2 != 0) && (cVar1 = FUN_18057a5b0(4), cVar1 != '\0')) {
      uVar3 = FUN_18057a310();
      uStack_58 = 0x83;
      FUN_18057a4b0(uVar3,4,&UNK_1807eb420,&UNK_1807eb448);
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

