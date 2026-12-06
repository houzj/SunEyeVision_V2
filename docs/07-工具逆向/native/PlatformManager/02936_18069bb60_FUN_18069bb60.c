
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18069bb60(undefined8 param_1,byte *param_2,int *param_3,undefined1 *param_4)

{
  char cVar1;
  double dVar2;
  bool bVar3;
  bool bVar4;
  byte bVar5;
  longlong lVar6;
  byte *pbVar7;
  int iVar8;
  longlong lVar9;
  int iVar10;
  int iVar11;
  int iVar12;
  undefined4 uVar13;
  undefined1 auStack_a8 [32];
  undefined1 *puStack_88;
  int *piStack_80;
  undefined8 uStack_78;
  undefined1 uStack_70;
  undefined7 uStack_6f;
  undefined8 uStack_60;
  ulonglong uStack_58;
  ulonglong uStack_50;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_50 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  pbVar7 = param_2;
  if (0xf < *(ulonglong *)(param_2 + 0x18)) {
    pbVar7 = *(byte **)param_2;
  }
  puStack_88 = param_4;
  piStack_80 = param_3;
  if (pbVar7 != (byte *)0x0) {
    iVar8 = 0;
    bVar5 = *pbVar7;
    if (bVar5 != 0) {
      do {
        if ((bVar5 & 0xc0) != 0x80) {
          iVar8 = iVar8 + 1;
        }
        pbVar7 = pbVar7 + 1;
        bVar5 = *pbVar7;
      } while (bVar5 != 0);
      if (0 < iVar8) {
        if (iVar8 == 1) {
          if (0xf < *(ulonglong *)(param_2 + 0x18)) {
            param_2 = *(byte **)param_2;
          }
          if ((byte)(*param_2 - 0x30) < 10) {
            iVar8 = atoi(param_2);
            *param_3 = iVar8;
            FUN_180577de0(param_4,&UNK_1807c90ad,0);
          }
        }
        else {
          iVar11 = 0;
          bVar4 = false;
          uStack_58 = 0xf;
          uStack_60 = 0;
          uStack_70 = 0;
          FUN_180577de0(&uStack_70);
          iVar8 = iVar8 + -1;
          iVar12 = 0;
          if (0 < iVar8) {
            lVar9 = 0;
            uVar13 = (undefined4)_UNK_1807ee840;
            do {
              if (3 < iVar12) {
code_r0x00018069bd2b:
                if (!bVar4) goto code_r0x00018069bd59;
                break;
              }
              pbVar7 = (byte *)func_0x000180577f10(param_2);
              if ((pbVar7 != (byte *)0x0) && (0 < iVar8)) {
                lVar9 = 0;
                iVar10 = 0;
                bVar3 = false;
                bVar5 = *pbVar7;
                while (bVar5 != 0) {
                  if ((bVar5 & 0xc0) != 0x80) {
                    if (bVar3) break;
                    iVar10 = iVar10 + 1;
                    bVar3 = false;
                    if (iVar10 == iVar8) {
                      bVar3 = true;
                    }
                  }
                  lVar9 = lVar9 + 1;
                  bVar5 = pbVar7[lVar9];
                }
              }
              lVar6 = func_0x000180577f10(param_2);
              cVar1 = *(char *)(lVar9 + lVar6);
              if (9 < (byte)(cVar1 - 0x30U)) goto code_r0x00018069bd2b;
              bVar4 = true;
              dVar2 = (double)func_0x000180746694(uVar13,(double)iVar12);
              iVar11 = iVar11 + (cVar1 + -0x30) * (int)dVar2;
              func_0x000180577f10(param_2);
              FUN_180577de0(&uStack_70);
              iVar8 = iVar8 + -1;
              iVar12 = iVar12 + 1;
            } while (0 < iVar8);
            *piStack_80 = iVar11;
            if (puStack_88 != &uStack_70) {
              FUN_180577f30(puStack_88,&uStack_70,0,0xffffffffffffffff);
            }
          }
code_r0x00018069bd59:
          if (0xf < uStack_58) {
            __3_YAXPEAX_Z(CONCAT71(uStack_6f,uStack_70));
          }
        }
      }
    }
  }
  FUN_180745b60(uStack_50 ^ (ulonglong)auStack_a8);
  return;
}

