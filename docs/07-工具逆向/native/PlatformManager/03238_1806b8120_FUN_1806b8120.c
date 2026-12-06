
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806b8120(longlong *param_1,undefined4 param_2,longlong param_3,ulonglong param_4)

{
  char cVar1;
  uint uVar2;
  int iVar3;
  undefined8 uVar4;
  undefined1 *puVar5;
  ulonglong uVar6;
  undefined4 *puVar7;
  undefined1 auStack_a8 [32];
  ulonglong uStack_88;
  undefined4 uStack_80;
  undefined1 *puStack_78;
  undefined8 uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  undefined8 uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  if (param_4 < 8) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_88 = CONCAT44(uStack_88._4_4_,0x3a5);
      FUN_18057a4b0(uVar4,4,&UNK_1807edcd8,&UNK_1807edcf8);
    }
  }
  else {
    uVar2 = ntohl(*(undefined4 *)(param_3 + 8));
    puVar7 = (undefined4 *)(param_3 + 0xc);
    uStack_48 = 0xf;
    uStack_50 = 0;
    uStack_60 = 0;
    if (0 < (int)uVar2) {
      uVar6 = (ulonglong)uVar2;
      do {
        uVar2 = ntohl(*puVar7);
        FUN_180577de0(&uStack_60,puVar7 + 1,uVar2);
        puVar7 = (undefined4 *)((longlong)(puVar7 + 1) + (ulonglong)uVar2);
        uVar2 = ntohl(*puVar7);
        puVar7 = puVar7 + 1;
        cVar1 = FUN_18057a5b0(1);
        if (cVar1 != '\0') {
          puVar5 = &uStack_60;
          if (0xf < uStack_48) {
            puVar5 = (undefined1 *)CONCAT71(uStack_5f,uStack_60);
          }
          if ((uRam00000001808793b0 & 1) == 0) {
            uRam00000001808793b0 = uRam00000001808793b0 | 1;
            uRam0000000180879360 = 1;
            uRam0000000180879368 = 0;
            uRam0000000180879370 = 0;
            uRam0000000180879378 = 0;
            uRam0000000180879380 = 0;
            uRam0000000180879388 = 0;
            uRam0000000180879390 = 0;
            uRam0000000180879398 = 0;
            uRam00000001808793a0 = 0;
            FUN_180745c88(&UNK_18075e4e0);
          }
          uStack_88 = CONCAT44(uStack_88._4_4_,0x3ba);
          uStack_80 = param_2;
          puStack_78 = puVar5;
          FUN_18057a4b0(0x180879360,1,&UNK_1807edcb8,&UNK_1807edcf8);
        }
        uStack_80 = CONCAT31(uStack_80._1_3_,1);
        uStack_88 = (ulonglong)uVar2;
        iVar3 = (**(code **)(*param_1 + 8))(param_1,param_2,&uStack_60,puVar7);
        if (iVar3 == 0) {
          puVar7 = (undefined4 *)((longlong)puVar7 + (ulonglong)uVar2);
        }
        else {
          cVar1 = FUN_18057a5b0(4);
          if (cVar1 != '\0') {
            uVar4 = FUN_18057a310();
            uStack_88 = CONCAT44(uStack_88._4_4_,0x3bf);
            uStack_80 = param_2;
            FUN_18057a4b0(uVar4,4,&UNK_1807edc98,&UNK_1807edcf8);
          }
        }
        uVar6 = uVar6 - 1;
      } while (uVar6 != 0);
    }
    if (0xf < uStack_48) {
      __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
    }
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_a8);
  return;
}

