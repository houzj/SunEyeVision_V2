
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806b2e50(undefined8 param_1,ulonglong param_2,undefined8 param_3,ulonglong param_4,
                  ulonglong *param_5)

{
  char cVar1;
  int iVar2;
  uint uVar3;
  int iVar4;
  undefined8 uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  undefined1 auStack_d8 [32];
  undefined4 uStack_b8;
  ulonglong uStack_b0;
  ulonglong uStack_a8;
  undefined4 uStack_98;
  undefined8 uStack_90;
  ulonglong uStack_88;
  undefined8 uStack_80;
  undefined *puStack_78;
  ulonglong uStack_70;
  undefined4 uStack_68;
  int iStack_64;
  undefined8 uStack_60;
  undefined8 uStack_58;
  longlong lStack_50;
  ulonglong uStack_48;
  
  uStack_80 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  uVar6 = 0;
  uStack_98 = 0;
  uStack_90 = param_3;
  uStack_88 = param_4;
  if (param_2 != 0) {
    cVar1 = FUN_18057a5b0(2);
    if (cVar1 != '\0') {
      uVar5 = FUN_18057a310();
      uStack_b8 = 0x235;
      uStack_b0 = param_2;
      FUN_18057a4b0(uVar5,2,&UNK_1807ed1a0,&UNK_1807ed148);
    }
    puStack_78 = &UNK_1807c5d10;
    uStack_70 = 0;
    uStack_60 = 0;
    uStack_58 = 0;
    lStack_50 = 0;
    _uStack_68 = 0;
    iVar2 = FUN_1806b2240();
    if (iVar2 == 0) {
      uVar7 = uVar6;
      iVar2 = (int)uStack_58;
      if (0 < (int)uStack_58) {
        do {
          uVar3 = FUN_1805738f0(*(undefined8 *)(uVar7 + 8 + lStack_50));
          if (uVar3 < 0x80) {
            iVar4 = 1;
          }
          else {
            iVar4 = func_0x0001806f88b0(uVar3);
          }
          iVar2 = iVar2 + iVar4 + uVar3;
          uVar3 = (int)uVar6 + 1;
          uVar6 = (ulonglong)uVar3;
          param_4 = uStack_88;
          param_3 = uStack_90;
          uVar7 = uVar7 + 8;
        } while ((int)uVar3 < (int)uStack_58);
      }
      if ((uStack_70 & 1) != 0) {
        iVar4 = FUN_1806f0fc0(uStack_70 & 0xfffffffffffffffe);
        iVar2 = iVar2 + iVar4;
      }
      _uStack_68 = CONCAT44(iVar2,uStack_68);
      *param_5 = (longlong)iVar2;
      if (param_4 < (ulonglong)(longlong)iVar2) {
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 != '\0') {
          uVar5 = FUN_18057a310();
          uStack_a8 = *param_5;
          uStack_b8 = 0x245;
          uStack_b0 = param_4;
          FUN_18057a4b0(uVar5,4,&UNK_1807e6628,&UNK_1807ed148);
        }
      }
      else {
        cVar1 = FUN_1806f61e0(&puStack_78,param_3,iVar2);
        if ((cVar1 == '\0') && (cVar1 = FUN_18057a5b0(4), cVar1 != '\0')) {
          uVar5 = FUN_18057a310();
          uStack_b8 = 0x24e;
          FUN_18057a4b0(uVar5,4,&UNK_1807ed0d0,&UNK_1807ed148);
        }
      }
    }
    else {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar5 = FUN_18057a310();
        uStack_b8 = 0x23e;
        FUN_18057a4b0(uVar5,4,&UNK_1807ed178,&UNK_1807ed148);
      }
    }
    puStack_78 = &UNK_1807c5d10;
    FUN_180578c10(&uStack_60);
    FUN_1805714c0(&uStack_70);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_d8);
  return;
}

