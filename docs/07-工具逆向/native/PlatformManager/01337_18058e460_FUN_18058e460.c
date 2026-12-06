
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058e460(longlong param_1,undefined8 param_2)

{
  bool bVar1;
  char cVar2;
  int iVar3;
  undefined4 uVar4;
  longlong lVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined1 auStack_b8 [32];
  undefined4 uStack_98;
  undefined8 *puStack_90;
  undefined8 *puStack_88;
  undefined4 uStack_80;
  undefined8 *puStack_78;
  undefined8 *puStack_70;
  longlong lStack_68;
  longlong lStack_60;
  undefined8 uStack_58;
  undefined8 auStack_50 [3];
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  puVar7 = (undefined8 *)0x0;
  puStack_70 = (undefined8 *)0x0;
  puVar8 = (undefined8 *)0x0;
  puStack_78 = (undefined8 *)0x0;
  lStack_68 = param_1;
  if ((param_1 != 0) && (lVar5 = _wfopen(param_1,&UNK_1807c96fc), lStack_60 = lVar5, lVar5 != 0)) {
    bVar1 = false;
    iVar3 = fseek(lVar5,0,2);
    puVar9 = puVar8;
    if (iVar3 < 0) {
      cVar2 = FUN_18057a5b0(4);
      puVar9 = puVar7;
      if (cVar2 != '\0') {
        uVar6 = FUN_18057a310();
        uStack_98 = 0x368;
        FUN_18057a4b0(uVar6,4,&UNK_1807caa50,&UNK_1807caa40);
        puVar9 = puVar8;
      }
    }
    else {
      iVar3 = ftell(lVar5);
      if (iVar3 < 0) {
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          uVar6 = FUN_18057a310();
          uStack_98 = 0x36e;
          FUN_18057a4b0(uVar6,4,&UNK_1807caa78,&UNK_1807caa40);
          puVar7 = (undefined8 *)0x0;
        }
      }
      else {
        puVar9 = (undefined8 *)(longlong)iVar3;
        puStack_78 = puVar9;
        puVar7 = (undefined8 *)func_0x000180745d3c(puVar9,0x180878bb9);
        puStack_70 = puVar7;
        if (puVar7 == (undefined8 *)0x0) {
          cVar2 = FUN_18057a5b0(4);
          if (cVar2 != '\0') {
            uVar6 = FUN_18057a310();
            uStack_98 = 0x376;
            puStack_90 = puVar9;
            FUN_18057a4b0(uVar6,4,&UNK_1807caaa0,&UNK_1807caa40);
          }
        }
        else {
          iVar3 = fseek(lVar5,0,0);
          if (iVar3 < 0) {
            cVar2 = FUN_18057a5b0(4);
            if (cVar2 != '\0') {
              uVar4 = GetLastError();
              uVar6 = FUN_18057a310();
              puStack_90 = (undefined8 *)CONCAT44(puStack_90._4_4_,uVar4);
              uStack_98 = 0x37c;
              FUN_18057a4b0(uVar6,4,&UNK_1807caad0,&UNK_1807caa40);
            }
          }
          else {
            puVar8 = (undefined8 *)fread(puVar7,1,puVar9,lVar5);
            if (puVar8 == puVar9) {
              bVar1 = true;
            }
            else {
              cVar2 = FUN_18057a5b0(4);
              if (cVar2 != '\0') {
                puStack_90 = (undefined8 *)FUN_1806ab720(auStack_50,param_1);
                if (0xf < (ulonglong)puStack_90[3]) {
                  puStack_90 = (undefined8 *)*puStack_90;
                }
                uVar4 = GetLastError();
                uVar6 = FUN_18057a310();
                uStack_98 = 0x382;
                puStack_88 = puVar9;
                uStack_80 = uVar4;
                FUN_18057a4b0(uVar6,4,&UNK_1807cab08,&UNK_1807caa40);
                if (0xf < uStack_38) {
                  __3_YAXPEAX_Z(auStack_50[0]);
                }
              }
            }
          }
        }
      }
    }
    if (bVar1) {
      FUN_180577de0(param_2,puVar7,puVar9);
    }
    fclose(lVar5);
    if (puVar7 != (undefined8 *)0x0) {
      ___V_YAXPEAX_Z(puVar7);
    }
  }
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_b8);
  return;
}

