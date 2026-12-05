
int FUN_1806aafb0(longlong param_1,longlong param_2,longlong param_3)

{
  ulonglong uVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  longlong lVar9;
  ulonglong uVar10;
  
  if (param_2 == 0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,4,&UNK_1807cae80,&UNK_1807ec4c8,0x17f);
    }
    return -0x1fffffff;
  }
  uVar1 = *(ulonglong *)(param_3 + 0x38);
  iVar3 = FUN_1806aa540(param_1,param_2,uVar1);
  if (iVar3 == 0) {
    cVar2 = FUN_18057a5b0(2);
    uVar8 = 0;
    if (cVar2 != '\0') {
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
      FUN_18057a4b0(0x180879360,2,&UNK_1807ec460,&UNK_1807ec4c8,0x18e,param_2,uVar1);
    }
    lVar5 = func_0x000180745d3c(*(undefined8 *)(param_1 + 0x30));
    if (lVar5 == 0) {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18057a310();
        FUN_18057a4b0(uVar4,4,&UNK_1807ec490,&UNK_1807ec4c8,0x192);
      }
      iVar3 = -0x1ffffffd;
      goto code_r0x0001806ab3c4;
    }
    uVar7 = *(ulonglong *)(param_1 + 0x30);
    uVar6 = uVar1 / uVar7;
    uVar10 = uVar8;
    if (uVar6 != 0) {
      do {
        iVar3 = FUN_1806aa990(param_3,lVar5,uVar7,uVar10);
        if (iVar3 != 0) {
          cVar2 = FUN_18057a5b0(4);
          if (cVar2 != '\0') {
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
            FUN_18057a4b0(0x180879360,4,&UNK_1807ec420,&UNK_1807ec4c8,0x19f);
          }
          goto code_r0x0001806ab3af;
        }
        iVar3 = FUN_1806aa8f0(param_1,lVar5,*(undefined8 *)(param_1 + 0x30),uVar10);
        if (iVar3 != 0) {
          cVar2 = FUN_18057a5b0(4);
          if (cVar2 != '\0') {
            uVar4 = FUN_18057a310();
            FUN_18057a4b0(uVar4,4,&UNK_1807ec440,&UNK_1807ec4c8,0x1a6);
          }
          goto code_r0x0001806ab3af;
        }
        uVar7 = *(ulonglong *)(param_1 + 0x30);
        uVar8 = uVar8 + 1;
        uVar10 = uVar8 * uVar7;
      } while (uVar8 < uVar6);
    }
    lVar9 = uVar1 - uVar10;
    if (lVar9 == 0) {
code_r0x0001806ab3ab:
      *(ulonglong *)(param_1 + 0x38) = uVar1;
    }
    else {
      iVar3 = FUN_1806aa990(param_3,lVar5,lVar9,uVar10);
      if (iVar3 == 0) {
        iVar3 = FUN_1806aa8f0(param_1,lVar5,lVar9,uVar10);
        if (iVar3 == 0) goto code_r0x0001806ab3ab;
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          uVar4 = FUN_18057a310();
          FUN_18057a4b0(uVar4,4,&UNK_1807ec550,&UNK_1807ec4c8,0x1be);
        }
      }
      else {
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          uVar4 = FUN_18057a310();
          FUN_18057a4b0(uVar4,4,&UNK_1807ec528,&UNK_1807ec4c8,0x1b7);
        }
      }
    }
code_r0x0001806ab3af:
    ___V_YAXPEAX_Z(lVar5);
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        uRam0000000180879368 = 0;
        uRam00000001808793a0 = 0;
        uRam0000000180879370 = 0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        FUN_180745c88(&UNK_18075e4e0);
      }
      FUN_18057a4b0(0x180879360,4,&UNK_1807ec4e8,&UNK_1807ec4c8,0x18b);
    }
  }
  if (iVar3 == 0) {
    return 0;
  }
code_r0x0001806ab3c4:
  FUN_1806aa780(param_1);
  return iVar3;
}

