
int FUN_180007d34(undefined8 param_1,undefined4 param_2,undefined8 param_3,uint param_4,
                 undefined4 *param_5,longlong param_6)

{
  longlong lVar1;
  int iVar2;
  uint uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined4 uVar6;
  undefined4 uVar7;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  undefined8 uStack_38;
  undefined8 uStack_30;
  
  lVar1 = param_6;
  *param_5 = 0;
  iVar2 = func_0x0001800080d0(*(undefined4 *)(param_6 + 4));
  if (iVar2 != 1) {
    return 0x12;
  }
  puVar4 = &param_6;
  puVar5 = &uStack_40;
  iVar2 = FUN_180012f40(&uStack_68,&uStack_60,&uStack_30,&uStack_58,&uStack_38,puVar5,puVar4,
                        &uStack_48,&uStack_50,0);
  uVar6 = (undefined4)((ulonglong)puVar5 >> 0x20);
  uVar7 = (undefined4)((ulonglong)puVar4 >> 0x20);
  if (iVar2 == 0) {
    puVar4 = (undefined8 *)FUN_180008c98();
    puVar5 = (undefined8 *)FUN_180008c98();
    if ((puVar5 == (undefined8 *)0x0) || (puVar4 == (undefined8 *)0x0)) {
      iVar2 = 0xd;
    }
    else {
      iVar2 = FUN_1800048f8(param_1,param_2,2,1,uStack_68,CONCAT44(uVar6,2),CONCAT44(uVar7,1),
                            uStack_60,0,0,0);
      if (iVar2 == 0) {
        iVar2 = FUN_180007294(param_6,*(longlong *)(lVar1 + 8) + 0x96);
        if (iVar2 == 0) {
          uVar3 = (*pcRam00000001808535f8)(param_6);
          if (uVar3 < param_4 << 3) {
            param_4 = uVar3 + 7 >> 3;
          }
          iVar2 = FUN_180007294(uStack_50,*(longlong *)(lVar1 + 8) + 0x10);
          if ((iVar2 == 0) ||
             ((((iVar2 = (*pcRam00000001808535f0)(uStack_68,0), iVar2 != 0 &&
                (iVar2 = (*pcRam00000001808535f0)(uStack_60,0), iVar2 != 0)) &&
               (iVar2 = (*pcRam00000001808535e8)(uStack_68,param_6), iVar2 == -1)) &&
              (iVar2 = (*pcRam00000001808535e8)(uStack_60,param_6), iVar2 == -1)))) {
            iVar2 = (*pcRam0000000180853630)(uStack_48,param_3,param_4);
            if (iVar2 == 0) {
              iVar2 = (*pcRam00000001808536a8)(uStack_60,param_6,uStack_58);
              if (iVar2 == 0) {
                iVar2 = (*pcRam0000000180853698)(uStack_48,uStack_58,param_6,uStack_38);
                if (iVar2 == 0) {
                  iVar2 = (*pcRam0000000180853698)(uStack_68,uStack_58,param_6,uStack_40);
                  if (iVar2 == 0) {
                    iVar2 = FUN_180007294(*puVar4,*(longlong *)(lVar1 + 8) + 0xd9);
                    if (iVar2 == 0) {
                      iVar2 = FUN_180007294(puVar4[1],*(longlong *)(lVar1 + 8) + 0x11c);
                      if (iVar2 == 0) {
                        iVar2 = (*pcRam00000001808535c8)(puVar4[2],1);
                        if (iVar2 == 0) {
                          iVar2 = (*pcRam00000001808535c0)(*(undefined8 *)(lVar1 + 0x10),*puVar5);
                          if (iVar2 == 0) {
                            iVar2 = (*pcRam00000001808535c0)
                                              (*(undefined8 *)(lVar1 + 0x18),puVar5[1]);
                            if (iVar2 == 0) {
                              iVar2 = (*pcRam00000001808535c0)
                                                (*(undefined8 *)(lVar1 + 0x20),puVar5[2]);
                              if (iVar2 == 0) {
                                iVar2 = FUN_180008268(puVar4,uStack_38,puVar5,uStack_40,puVar4,
                                                      uStack_50);
                                if (iVar2 == 0) {
                                  iVar2 = (*pcRam0000000180853670)(*puVar4,param_6,0,uStack_30);
                                  if (iVar2 == 0) {
                                    iVar2 = (*pcRam00000001808535e8)(uStack_30,uStack_68);
                                    if (iVar2 == 0) {
                                      *param_5 = 1;
                                    }
                                    iVar2 = 0;
                                  }
                                }
                              }
                            }
                          }
                        }
                      }
                    }
                  }
                }
              }
            }
          }
          else {
            iVar2 = 7;
          }
        }
      }
    }
    FUN_180008ce4(puVar4);
    FUN_180008ce4(puVar5);
    FUN_180012fb4(uStack_68,uStack_60,uStack_30,uStack_58,uStack_38,uStack_40,param_6,uStack_48,
                  uStack_50,0);
    return iVar2;
  }
  return 0xd;
}

