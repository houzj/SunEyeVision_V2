
ulonglong FUN_180007ad4(undefined8 param_1,uint param_2,undefined8 param_3,undefined8 param_4,
                       int *param_5)

{
  int *piVar1;
  int iVar2;
  uint uVar3;
  ulonglong uVar4;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined1 auStack_50 [16];
  undefined8 uStack_40;
  undefined8 uStack_28;
  
  piVar1 = param_5;
  if (*param_5 == 1) {
    iVar2 = func_0x0001800080d0(param_5[1]);
    if (iVar2 == 1) {
      uVar4 = FUN_180012f40(&uStack_60,&uStack_68,&param_5,&uStack_58,0);
      if ((int)uVar4 == 0) {
        uVar3 = FUN_180007294(param_5,*(longlong *)(piVar1 + 2) + 0x96);
        uVar4 = (ulonglong)uVar3;
        if (uVar3 == 0) {
          uVar3 = (*pcRam00000001808535f8)(param_5);
          if (uVar3 < param_2 << 3) {
            param_2 = uVar3 + 7 >> 3;
          }
          uVar3 = (*pcRam0000000180853630)(uStack_58,param_1,param_2);
          uVar4 = (ulonglong)uVar3;
          if (uVar3 == 0) {
            do {
              while( true ) {
                uVar3 = FUN_1800078bc(auStack_50,*(undefined8 *)(piVar1 + 2));
                uVar4 = (ulonglong)uVar3;
                if (uVar3 != 0) goto code_r0x000180007cf3;
                uVar3 = (*pcRam0000000180853670)(uStack_40,param_5,0,uStack_60);
                uVar4 = (ulonglong)uVar3;
                if (uVar3 != 0) goto code_r0x000180007cea;
                iVar2 = (*pcRam00000001808535f0)(uStack_60,0);
                if (iVar2 != 0) break;
                FUN_180007480(auStack_50);
              }
              uVar3 = (*pcRam00000001808536a8)(uStack_28,param_5,uStack_28);
              uVar4 = (ulonglong)uVar3;
              if (uVar3 != 0) {
code_r0x000180007cea:
                FUN_180007480(auStack_50);
                goto code_r0x000180007cf3;
              }
              uVar3 = (*pcRam0000000180853698)
                                (*(undefined8 *)(piVar1 + 10),uStack_60,param_5,uStack_68);
              uVar4 = (ulonglong)uVar3;
              if (uVar3 != 0) goto code_r0x000180007cea;
              uVar3 = (*pcRam0000000180853638)(uStack_58,uStack_68,uStack_68);
              uVar4 = (ulonglong)uVar3;
              if (uVar3 != 0) goto code_r0x000180007cea;
              uVar3 = (*pcRam0000000180853670)(uStack_68,param_5,0,uStack_68);
              uVar4 = (ulonglong)uVar3;
              if (uVar3 != 0) goto code_r0x000180007cea;
              uVar3 = (*pcRam0000000180853698)(uStack_68,uStack_28,param_5,uStack_68);
              uVar4 = (ulonglong)uVar3;
              if (uVar3 != 0) goto code_r0x000180007cea;
              FUN_180007480(auStack_50);
              iVar2 = (*pcRam00000001808535f0)(uStack_68,0);
            } while (iVar2 == 0);
            uVar3 = FUN_180005ba4(param_3,param_4,2,1,uStack_60,2,1,uStack_68,0,0,0);
            uVar4 = (ulonglong)uVar3;
          }
        }
code_r0x000180007cf3:
        FUN_180012fb4(uStack_60,uStack_68,param_5,uStack_58,0);
      }
    }
    else {
      uVar4 = 0x12;
    }
  }
  else {
    uVar4 = 0xf;
  }
  return uVar4;
}

