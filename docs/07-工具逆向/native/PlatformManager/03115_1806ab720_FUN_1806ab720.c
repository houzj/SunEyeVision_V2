
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806ab720(undefined8 *param_1,longlong param_2)

{
  bool bVar1;
  char cVar2;
  int iVar3;
  longlong lVar4;
  undefined8 uVar5;
  char *pcVar6;
  char *pcVar7;
  char *pcVar8;
  undefined1 auStack_1c8 [32];
  char *pcStack_1a8;
  int iStack_1a0;
  undefined8 uStack_198;
  undefined8 uStack_190;
  undefined1 uStack_188;
  char *pcStack_180;
  undefined8 *puStack_178;
  undefined4 uStack_170;
  undefined8 uStack_168;
  undefined1 uStack_160;
  undefined7 uStack_15f;
  longlong lStack_150;
  ulonglong uStack_148;
  char cStack_138;
  undefined1 auStack_137 [255];
  ulonglong uStack_38;
  
  uStack_168 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_1c8;
  pcVar8 = (char *)0x0;
  uStack_170 = 0;
  puStack_178 = param_1;
  if (param_2 != 0) {
    pcVar7 = (char *)0xffffffffffffffff;
    lVar4 = -1;
    do {
      lVar4 = lVar4 + 1;
    } while (*(short *)(param_2 + lVar4 * 2) != 0);
    if (lVar4 != 0) {
      pcStack_180 = (char *)0x0;
      uStack_148 = 0xf;
      lStack_150 = 0;
      uStack_160 = 0;
      FUN_180577de0(&uStack_160,&UNK_1807c90ad,0);
      cStack_138 = '\0';
      func_0x000180746610(auStack_137,0,0xff);
      bVar1 = false;
      uStack_188 = 0;
      uStack_190 = 0;
      uStack_198 = 0;
      iStack_1a0 = 0;
      pcStack_1a8 = (char *)0x0;
      iVar3 = WideCharToMultiByte(0xfde9,0,param_2,0xffffffff);
      if (iVar3 < 1) {
        cVar2 = FUN_18057a5b0(4);
        pcVar6 = pcVar8;
        if (cVar2 != '\0') {
          iVar3 = GetLastError();
          uVar5 = FUN_18057a310();
          pcStack_1a8 = (char *)CONCAT44(pcStack_1a8._4_4_,0x123);
          iStack_1a0 = iVar3;
code_r0x0001806ab844:
          FUN_18057a4b0(uVar5,4,&UNK_1807ec598,&UNK_1807ec588);
        }
      }
      else {
        bVar1 = 0x100 < iVar3;
        if (bVar1) {
          pcVar6 = (char *)func_0x000180745af4((longlong)iVar3);
          uStack_188 = 1;
        }
        else {
          pcVar6 = &cStack_138;
        }
        uStack_190 = 0;
        uStack_198 = 0;
        pcStack_1a8 = pcVar6;
        iStack_1a0 = iVar3;
        pcStack_180 = pcVar6;
        iVar3 = WideCharToMultiByte(0xfde9,0,param_2,0xffffffff);
        if (iVar3 < 1) {
          cVar2 = FUN_18057a5b0(4);
          if (cVar2 != '\0') {
            iVar3 = GetLastError();
            uVar5 = FUN_18057a310();
            pcStack_1a8 = (char *)CONCAT44(pcStack_1a8._4_4_,0x135);
            iStack_1a0 = iVar3;
            goto code_r0x0001806ab844;
          }
        }
        else {
          cVar2 = *pcVar6;
          while (cVar2 != '\0') {
            pcVar7 = pcVar7 + 1;
            pcVar8 = pcVar7;
            cVar2 = pcVar6[(longlong)pcVar7];
          }
          FUN_180577de0(&uStack_160,pcVar6,pcVar8);
        }
      }
      if ((bVar1) && (pcVar6 != (char *)0x0)) {
        ___V_YAXPEAX_Z(pcVar6);
      }
      param_1[3] = 0xf;
      param_1[2] = 0;
      *(undefined1 *)param_1 = 0;
      if (uStack_148 < 0x10) {
        if (lStack_150 != -1) {
          memmove(param_1,&uStack_160);
        }
      }
      else {
        *param_1 = CONCAT71(uStack_15f,uStack_160);
      }
      param_1[2] = lStack_150;
      param_1[3] = uStack_148;
      goto code_r0x0001806ab9ab;
    }
  }
  param_1[3] = 0xf;
  param_1[2] = 0;
  *(undefined1 *)param_1 = 0;
  FUN_180577de0(param_1,&UNK_1807c90ad,0);
code_r0x0001806ab9ab:
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_1c8);
  return;
}

