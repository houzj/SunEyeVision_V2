
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e6d30(undefined8 param_1,longlong param_2)

{
  ulonglong uVar1;
  char cVar2;
  int iVar3;
  uint uVar4;
  undefined8 uVar5;
  undefined1 *puVar6;
  ulonglong uVar7;
  undefined1 auStack_68 [32];
  undefined4 uStack_48;
  undefined *puStack_40;
  undefined8 uStack_38;
  undefined1 uStack_30;
  undefined7 uStack_2f;
  ulonglong uStack_20;
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  uStack_18 = 0xf;
  uStack_20 = 0;
  uStack_30 = 0;
  FUN_180577de0(&uStack_30,&UNK_1807c90ad,0);
  if ((param_2 == 0) || (iVar3 = FUN_180678f50(param_2,&uStack_30), uVar1 = uStack_20, iVar3 != 0))
  {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar5 = FUN_18057a310();
      puStack_40 = &UNK_1807d9490;
      uStack_48 = 0x184c;
      FUN_18057a4b0(uVar5,4,&UNK_1807cc748,&UNK_1807d9460);
    }
  }
  else {
    puVar6 = &uStack_30;
    if (0xf < uStack_18) {
      puVar6 = (undefined1 *)CONCAT71(uStack_2f,uStack_30);
    }
    uVar7 = 6;
    if (uStack_20 < 6) {
      uVar7 = uStack_20;
    }
    if (uVar7 == 0) {
      uVar4 = 0;
    }
    else {
      uVar4 = func_0x00018074660a(puVar6,&UNK_1807d9580);
    }
    if (uVar4 == 0) {
      if (uVar1 < 6) goto code_r0x0001805e6ea5;
      uVar4 = (uint)(uVar1 != 6);
    }
    if (uVar4 == 0) {
      cVar2 = FUN_18057a5b0(2);
      if (cVar2 != '\0') {
        uVar5 = FUN_18057a310();
        uStack_48 = 0x1850;
        FUN_18057a4b0(uVar5,2,&UNK_1807d9558,&UNK_1807d9460);
      }
      if ((uRam0000000180879578 & 1) == 0) {
        uRam0000000180879578 = uRam0000000180879578 | 1;
        FUN_1805a6e80();
        FUN_180745c88(&UNK_18075e9f0);
      }
      (**(code **)(lRam0000000180879460 + 0x20))(0x180879460,0);
    }
  }
code_r0x0001805e6ea5:
  if (0xf < uStack_18) {
    __3_YAXPEAX_Z(CONCAT71(uStack_2f,uStack_30));
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_68);
  return;
}

