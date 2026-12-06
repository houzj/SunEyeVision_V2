
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058e250(longlong param_1,longlong param_2,int param_3)

{
  char cVar1;
  undefined4 uVar2;
  longlong lVar3;
  longlong lVar4;
  undefined8 uVar5;
  undefined1 auStack_98 [32];
  undefined4 uStack_78;
  undefined8 *puStack_70;
  undefined4 uStack_68;
  longlong lStack_58;
  longlong lStack_50;
  undefined8 uStack_48;
  undefined8 auStack_40 [3];
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  lStack_50 = param_1;
  if (((param_1 == 0) || (param_2 == 0)) || (param_3 < 1)) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar5 = FUN_18057a310();
      uStack_78 = 0x313;
      FUN_18057a4b0(uVar5,4,&UNK_1807ca998,&UNK_1807ca988);
    }
  }
  else {
    lVar3 = _wfopen(param_1,&UNK_1807c9254);
    lStack_58 = lVar3;
    if (lVar3 == 0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        puStack_70 = (undefined8 *)FUN_1806ab720(auStack_40,param_1);
        if (0xf < (ulonglong)puStack_70[3]) {
          puStack_70 = (undefined8 *)*puStack_70;
        }
        uVar2 = GetLastError();
        uVar5 = FUN_18057a310();
        uStack_78 = 0x349;
        uStack_68 = uVar2;
        FUN_18057a4b0(uVar5,4,&UNK_1807caa10,&UNK_1807ca988);
        if (0xf < uStack_28) {
          __3_YAXPEAX_Z(auStack_40[0]);
        }
      }
    }
    else {
      lVar4 = fwrite(param_2,1,(longlong)param_3,lVar3);
      if (param_3 == lVar4) {
        fflush(lVar3);
        uVar2 = _fileno(lVar3);
        _commit(uVar2);
        fclose(lVar3);
        lStack_58 = 0;
      }
      else {
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 != '\0') {
          puStack_70 = (undefined8 *)FUN_1806ab720(auStack_40,param_1);
          if (0xf < (ulonglong)puStack_70[3]) {
            puStack_70 = (undefined8 *)*puStack_70;
          }
          uVar5 = FUN_18057a310();
          uStack_78 = 0x324;
          FUN_18057a4b0(uVar5,4,&UNK_1807ca9c0,&UNK_1807ca988);
          if (0xf < uStack_28) {
            __3_YAXPEAX_Z(auStack_40[0]);
          }
        }
        fclose(lVar3);
      }
    }
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_98);
  return;
}

