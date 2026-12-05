
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806aa540(longlong *param_1,char *param_2,longlong param_3)

{
  char cVar1;
  undefined4 uVar2;
  longlong lVar3;
  undefined8 uVar4;
  undefined8 ***pppuVar5;
  longlong lVar6;
  undefined1 auStack_88 [32];
  undefined4 uStack_68;
  char *pcStack_60;
  undefined8 uStack_58;
  undefined8 uStack_48;
  undefined8 **appuStack_40 [3];
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  if ((param_2 == (char *)0x0) || (param_3 == 0)) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_68 = 0x57;
      FUN_18057a4b0(uVar4,4,&UNK_1807ec088,&UNK_1807ec068);
    }
  }
  else {
    FUN_1806aa780();
    FUN_1806ab460(appuStack_40,param_2);
    pppuVar5 = appuStack_40;
    if (7 < uStack_28) {
      pppuVar5 = (undefined8 ***)appuStack_40[0];
    }
    lVar6 = 0;
    uStack_58 = 0;
    pcStack_60 = (char *)CONCAT44(pcStack_60._4_4_,0x80);
    uStack_68 = 2;
    lVar3 = CreateFileW(pppuVar5,0xc0000000,7,0);
    *param_1 = lVar3;
    if (lVar3 == -1) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar2 = GetLastError();
        uVar4 = FUN_18057a310();
        uStack_58 = CONCAT44(uStack_58._4_4_,uVar2);
        uStack_68 = 99;
        pcStack_60 = param_2;
        FUN_18057a4b0(uVar4,4,&UNK_1807ec1c8,&UNK_1807ec068);
      }
    }
    else {
      if (*param_2 != '\0') {
        lVar6 = -1;
        do {
          lVar6 = lVar6 + 1;
        } while (param_2[lVar6] != '\0');
      }
      FUN_180577de0(param_1 + 2,param_2,lVar6);
      cVar1 = FUN_1806aa430(param_1,*param_1,param_3);
      if (cVar1 == '\0') {
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 != '\0') {
          uVar4 = FUN_18057a310();
          uStack_68 = 0x74;
          FUN_18057a4b0(uVar4,4,&UNK_1807ec1f0,&UNK_1807ec068);
        }
      }
      else {
        pcStack_60 = (char *)0x0;
        uStack_68 = 0;
        lVar3 = CreateFileMappingW(*param_1,0,4);
        param_1[1] = lVar3;
        if ((lVar3 == 0) && (cVar1 = FUN_18057a5b0(4), cVar1 != '\0')) {
          uVar2 = GetLastError();
          uVar4 = FUN_18057a310();
          uStack_58 = CONCAT44(uStack_58._4_4_,uVar2);
          uStack_68 = 0x7d;
          pcStack_60 = param_2;
          FUN_18057a4b0(uVar4,4,&UNK_1807ec180,&UNK_1807ec068);
        }
      }
    }
    if (7 < uStack_28) {
      __3_YAXPEAX_Z(appuStack_40[0]);
    }
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_88);
  return;
}

