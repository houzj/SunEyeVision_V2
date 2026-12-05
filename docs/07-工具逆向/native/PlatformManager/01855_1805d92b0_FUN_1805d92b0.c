
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805d92b0(longlong param_1,undefined1 *param_2,undefined1 *param_3)

{
  undefined4 uVar1;
  undefined4 uVar2;
  char cVar3;
  int iVar4;
  int iVar5;
  undefined4 uVar6;
  undefined8 uVar7;
  undefined1 *puVar8;
  undefined1 auStack_128 [32];
  undefined1 *puStack_108;
  undefined1 *puStack_100;
  undefined1 *puStack_f8;
  undefined1 *puStack_f0;
  undefined4 uStack_e8;
  undefined1 *puStack_e0;
  undefined4 uStack_d8;
  int aiStack_d4 [3];
  undefined1 uStack_c8;
  undefined7 uStack_c7;
  undefined8 uStack_b8;
  ulonglong uStack_b0;
  undefined1 uStack_a8;
  undefined7 uStack_a7;
  undefined8 uStack_98;
  ulonglong uStack_90;
  undefined1 uStack_88;
  undefined7 uStack_87;
  undefined8 uStack_78;
  ulonglong uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  aiStack_d4[1] = -2;
  aiStack_d4[2] = -1;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_128;
  if ((param_2 != (undefined1 *)0x0) && (param_3 != (undefined1 *)0x0)) {
    cVar3 = FUN_18057a5b0(2);
    if (cVar3 != '\0') {
      uVar7 = FUN_18057a310();
      puStack_108 = (undefined1 *)CONCAT44(puStack_108._4_4_,0x6e0);
      puStack_100 = param_2;
      FUN_18057a4b0(uVar7,2,&UNK_1807d6598,&UNK_1807d65b8);
    }
    aiStack_d4[0] = 0;
    uStack_90 = 0xf;
    uStack_98 = 0;
    uStack_a8 = 0;
    FUN_180577de0(&uStack_a8,&UNK_1807c90ad,0);
    iVar4 = FUN_1805e4560(param_1,param_2,aiStack_d4,&uStack_a8);
    iVar5 = aiStack_d4[0];
    if (iVar4 == 0) {
      cVar3 = (**(code **)(*(longlong *)(param_1 + 0x7d490) + 0x10))
                        (param_1 + 0x7d490,aiStack_d4[0]);
      if (cVar3 == '\0') {
        uStack_d8 = 0;
        iVar5 = FUN_1806976e0(param_1 + 0x7d490,iVar5,&uStack_d8);
        if (iVar5 == 0) {
          FUN_18058c670(&uStack_88);
          uVar6 = atoi(param_3);
          iVar5 = aiStack_d4[0];
          uVar2 = uStack_d8;
          LOCK();
          *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
          UNLOCK();
          uVar1 = *(undefined4 *)(param_1 + 0x7d420);
          uStack_b0 = 0xf;
          uStack_b8 = 0;
          uStack_c8 = 0;
          if (aiStack_d4[0] == 2) {
            puStack_100 = &uStack_c8;
            puStack_108 = &uStack_88;
            iVar4 = FUN_180668410();
          }
          else {
            puStack_f0 = &uStack_c8;
            puStack_f8 = &uStack_88;
            puStack_100 = &uStack_a8;
            puStack_108 = param_2;
            if (aiStack_d4[0] == 0x14) {
              if (0xf < uStack_90) {
                puStack_100 = (undefined1 *)CONCAT71(uStack_a7,uStack_a8);
              }
              iVar4 = FUN_1806679c0();
            }
            else {
              if (0xf < uStack_90) {
                puStack_100 = (undefined1 *)CONCAT71(uStack_a7,uStack_a8);
              }
              iVar4 = FUN_180666160(puStack_f8,uVar1,uVar6,uStack_d8);
            }
          }
          if (iVar4 == 0) {
            uStack_50 = 0xf;
            uStack_58 = 0;
            uStack_68 = 0;
            FUN_180577de0(&uStack_68,&UNK_1807c90ad,0);
            puVar8 = &uStack_c8;
            if (0xf < uStack_b0) {
              puVar8 = (undefined1 *)CONCAT71(uStack_c7,uStack_c8);
            }
            puStack_100 = (undefined1 *)((ulonglong)puStack_100 & 0xffffffffffffff00);
            puStack_108 = &uStack_68;
            iVar4 = FUN_1805de710(param_1,puVar8,uStack_b8,uVar1);
            if (iVar4 == 0) {
              cVar3 = FUN_18057a5b0(1);
              if (cVar3 != '\0') {
                puVar8 = &uStack_88;
                if (0xf < uStack_70) {
                  puVar8 = (undefined1 *)CONCAT71(uStack_87,uStack_88);
                }
                uVar7 = FUN_18057a310();
                uStack_e8 = uVar2;
                puStack_f0 = (undefined1 *)CONCAT44(puStack_f0._4_4_,iVar5);
                puStack_108 = (undefined1 *)CONCAT44(puStack_108._4_4_,0x71e);
                puStack_100 = param_3;
                puStack_f8 = param_2;
                puStack_e0 = puVar8;
                FUN_18057a4b0(uVar7,1,&UNK_1807d67a0,&UNK_1807d65b8);
              }
            }
            else {
              cVar3 = FUN_18057a5b0(4);
              if (cVar3 != '\0') {
                uVar7 = FUN_18057a310();
                puStack_e0 = (undefined1 *)CONCAT44(puStack_e0._4_4_,iVar4);
                uStack_e8 = uVar2;
                puStack_f0 = (undefined1 *)CONCAT44(puStack_f0._4_4_,iVar5);
                puStack_108 = (undefined1 *)CONCAT44(puStack_108._4_4_,0x71a);
                puStack_100 = param_3;
                puStack_f8 = param_2;
                FUN_18057a4b0(uVar7,4,&UNK_1807d6620,&UNK_1807d65b8);
              }
            }
            if (0xf < uStack_50) {
              __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
            }
            uStack_50 = 0xf;
            uStack_58 = 0;
            uStack_68 = 0;
          }
          else {
            cVar3 = FUN_18057a5b0(4);
            if (cVar3 != '\0') {
              uVar7 = FUN_18057a310();
              puStack_e0 = (undefined1 *)CONCAT44(puStack_e0._4_4_,iVar4);
              uStack_e8 = uVar2;
              puStack_f0 = (undefined1 *)CONCAT44(puStack_f0._4_4_,iVar5);
              puStack_108 = (undefined1 *)CONCAT44(puStack_108._4_4_,0x712);
              puStack_100 = param_3;
              puStack_f8 = param_2;
              FUN_18057a4b0(uVar7,4,&UNK_1807d6680,&UNK_1807d65b8);
            }
          }
          if (0xf < uStack_b0) {
            __3_YAXPEAX_Z(CONCAT71(uStack_c7,uStack_c8));
          }
          uStack_b0 = 0xf;
          uStack_b8 = 0;
          uStack_c8 = 0;
          if (0xf < uStack_70) {
            __3_YAXPEAX_Z(CONCAT71(uStack_87,uStack_88));
          }
          uStack_70 = 0xf;
          uStack_78 = 0;
          uStack_88 = 0;
        }
        else {
          cVar3 = FUN_18057a5b0(4);
          if (cVar3 != '\0') {
            uVar7 = FUN_18057a310();
            puStack_108 = (undefined1 *)CONCAT44(puStack_108._4_4_,0x6f9);
            puStack_100 = param_2;
            FUN_18057a4b0(uVar7,4,&UNK_1807d66d0,&UNK_1807d65b8);
          }
        }
      }
      else {
        cVar3 = FUN_18057a5b0(4);
        if (cVar3 != '\0') {
          uVar1 = *(undefined4 *)(param_1 + 0x7d4d0);
          uVar7 = FUN_18057a310();
          puStack_f8 = (undefined1 *)CONCAT44(puStack_f8._4_4_,uVar1);
          puStack_108 = (undefined1 *)CONCAT44(puStack_108._4_4_,0x6f0);
          puStack_100 = param_2;
          FUN_18057a4b0(uVar7,4,&UNK_1807d66f8,&UNK_1807d65b8);
        }
      }
    }
    else {
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar7 = FUN_18057a310();
        puStack_f8 = (undefined1 *)CONCAT44(puStack_f8._4_4_,iVar4);
        puStack_108 = (undefined1 *)CONCAT44(puStack_108._4_4_,0x6e9);
        puStack_100 = param_2;
        FUN_18057a4b0(uVar7,4,&UNK_1807d6560,&UNK_1807d65b8);
      }
    }
    if (0xf < uStack_90) {
      __3_YAXPEAX_Z(CONCAT71(uStack_a7,uStack_a8));
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_128);
  return;
}

