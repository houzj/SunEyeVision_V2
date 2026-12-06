
ulonglong FUN_180009530(undefined8 *param_1,undefined8 *param_2,undefined8 param_3,
                       undefined8 param_4)

{
  undefined8 uVar1;
  uint uVar2;
  int iVar3;
  ulonglong uVar4;
  undefined8 uStack_28;
  undefined8 uStack_20;
  
  uVar4 = FUN_180012f40(&uStack_28,&uStack_20,0);
  if ((int)uVar4 != 0) {
    return uVar4;
  }
  if (param_1 != param_2) {
    uVar2 = (*pcRam00000001808535c0)(*param_1,*param_2);
    uVar4 = (ulonglong)uVar2;
    if (uVar2 != 0) goto code_r0x000180009a54;
    uVar2 = (*pcRam00000001808535c0)(param_1[1],param_2[1]);
    uVar4 = (ulonglong)uVar2;
    if (uVar2 != 0) goto code_r0x000180009a54;
    uVar2 = (*pcRam00000001808535c0)(param_1[2],param_2[2]);
    uVar4 = (ulonglong)uVar2;
    if (uVar2 != 0) goto code_r0x000180009a54;
  }
  uVar2 = (*pcRam0000000180853668)(param_2[2],uStack_28);
  uVar4 = (ulonglong)uVar2;
  if (uVar2 == 0) {
    uVar2 = (*pcRam00000001808536c0)(uStack_28,param_3,param_4);
    uVar4 = (ulonglong)uVar2;
    if (uVar2 == 0) {
      uVar2 = (*pcRam0000000180853658)(param_2[2],param_2[1],param_2[2]);
      uVar4 = (ulonglong)uVar2;
      if (uVar2 == 0) {
        uVar2 = (*pcRam00000001808536c0)(param_2[2],param_3,param_4);
        uVar4 = (ulonglong)uVar2;
        if (uVar2 == 0) {
          uVar1 = param_2[2];
          uVar2 = (*pcRam0000000180853638)(uVar1,uVar1,uVar1);
          uVar4 = (ulonglong)uVar2;
          if (uVar2 == 0) {
            iVar3 = (*pcRam00000001808535e8)(param_2[2],param_3);
            if (iVar3 != -1) {
              uVar2 = (*pcRam0000000180853648)(param_2[2],param_3,param_2[2]);
              uVar4 = (ulonglong)uVar2;
              if (uVar2 != 0) goto code_r0x000180009a54;
            }
            uVar2 = (*pcRam0000000180853648)(*param_2,uStack_28,uStack_20);
            uVar4 = (ulonglong)uVar2;
            if (uVar2 == 0) {
              iVar3 = (*pcRam00000001808535f0)(uStack_20,0);
              if (iVar3 == -1) {
                uVar2 = (*pcRam0000000180853638)(uStack_20,param_3,uStack_20);
                uVar4 = (ulonglong)uVar2;
                if (uVar2 != 0) goto code_r0x000180009a54;
              }
              uVar2 = (*pcRam0000000180853638)(uStack_28,*param_2,uStack_28);
              uVar4 = (ulonglong)uVar2;
              if (uVar2 == 0) {
                iVar3 = (*pcRam00000001808535e8)(uStack_28,param_3);
                if (iVar3 != -1) {
                  uVar2 = (*pcRam0000000180853648)(uStack_28,param_3,uStack_28);
                  uVar4 = (ulonglong)uVar2;
                  if (uVar2 != 0) goto code_r0x000180009a54;
                }
                uVar2 = (*pcRam0000000180853658)(uStack_28,uStack_20,uStack_20);
                uVar4 = (ulonglong)uVar2;
                if (uVar2 == 0) {
                  uVar2 = (*pcRam00000001808536c0)(uStack_20,param_3,param_4);
                  uVar4 = (ulonglong)uVar2;
                  if (uVar2 == 0) {
                    uVar2 = (*pcRam0000000180853638)(uStack_20,uStack_20,uStack_28);
                    uVar4 = (ulonglong)uVar2;
                    if (uVar2 == 0) {
                      iVar3 = (*pcRam00000001808535e8)(uStack_28,param_3);
                      if (iVar3 != -1) {
                        uVar2 = (*pcRam0000000180853648)(uStack_28,param_3,uStack_28);
                        uVar4 = (ulonglong)uVar2;
                        if (uVar2 != 0) goto code_r0x000180009a54;
                      }
                      uVar2 = (*pcRam0000000180853638)(uStack_28,uStack_20,uStack_28);
                      uVar4 = (ulonglong)uVar2;
                      if (uVar2 == 0) {
                        iVar3 = (*pcRam00000001808535e8)(uStack_28,param_3);
                        if (iVar3 != -1) {
                          uVar2 = (*pcRam0000000180853648)(uStack_28,param_3,uStack_28);
                          uVar4 = (ulonglong)uVar2;
                          if (uVar2 != 0) goto code_r0x000180009a54;
                        }
                        uVar1 = param_2[1];
                        uVar2 = (*pcRam0000000180853638)(uVar1,uVar1,uVar1);
                        uVar4 = (ulonglong)uVar2;
                        if (uVar2 == 0) {
                          iVar3 = (*pcRam00000001808535e8)(param_2[1],param_3);
                          if (iVar3 != -1) {
                            uVar2 = (*pcRam0000000180853648)(param_2[1],param_3,param_2[1]);
                            uVar4 = (ulonglong)uVar2;
                            if (uVar2 != 0) goto code_r0x000180009a54;
                          }
                          uVar2 = (*pcRam0000000180853668)(param_2[1],param_2[1]);
                          uVar4 = (ulonglong)uVar2;
                          if (uVar2 == 0) {
                            uVar2 = (*pcRam00000001808536c0)(param_2[1],param_3,param_4);
                            uVar4 = (ulonglong)uVar2;
                            if (uVar2 == 0) {
                              uVar2 = (*pcRam0000000180853668)(param_2[1],uStack_20);
                              uVar4 = (ulonglong)uVar2;
                              if (uVar2 == 0) {
                                uVar2 = (*pcRam00000001808536c0)(uStack_20,param_3,param_4);
                                uVar4 = (ulonglong)uVar2;
                                if (uVar2 == 0) {
                                  iVar3 = (*pcRam00000001808535e0)(uStack_20);
                                  if (iVar3 < 1) {
                                    uVar2 = 0;
                                  }
                                  else {
                                    uVar2 = (*pcRam00000001808535d8)(uStack_20,0);
                                    uVar2 = uVar2 & 1;
                                  }
                                  if (uVar2 != 0) {
                                    uVar2 = (*pcRam0000000180853638)(uStack_20,param_3,uStack_20);
                                    uVar4 = (ulonglong)uVar2;
                                    if (uVar2 != 0) goto code_r0x000180009a54;
                                  }
                                  uVar2 = (*pcRam0000000180853678)(uStack_20,uStack_20);
                                  uVar4 = (ulonglong)uVar2;
                                  if (uVar2 == 0) {
                                    uVar2 = (*pcRam0000000180853658)(param_2[1],*param_2,param_2[1])
                                    ;
                                    uVar4 = (ulonglong)uVar2;
                                    if (uVar2 == 0) {
                                      uVar2 = (*pcRam00000001808536c0)(param_2[1],param_3,param_4);
                                      uVar4 = (ulonglong)uVar2;
                                      if (uVar2 == 0) {
                                        uVar2 = (*pcRam0000000180853668)(uStack_28,*param_2);
                                        uVar4 = (ulonglong)uVar2;
                                        if (uVar2 == 0) {
                                          uVar2 = (*pcRam00000001808536c0)(*param_2,param_3,param_4)
                                          ;
                                          uVar4 = (ulonglong)uVar2;
                                          if (uVar2 == 0) {
                                            uVar2 = (*pcRam0000000180853648)(*param_2,param_2[1]);
                                            uVar4 = (ulonglong)uVar2;
                                            if (uVar2 == 0) {
                                              iVar3 = (*pcRam00000001808535f0)(*param_2,0);
                                              if (iVar3 == -1) {
                                                uVar2 = (*pcRam0000000180853638)(*param_2,param_3);
                                                uVar4 = (ulonglong)uVar2;
                                                if (uVar2 != 0) goto code_r0x000180009a54;
                                              }
                                              uVar2 = (*pcRam0000000180853648)(*param_2,param_2[1]);
                                              uVar4 = (ulonglong)uVar2;
                                              if (uVar2 == 0) {
                                                iVar3 = (*pcRam00000001808535f0)(*param_2,0);
                                                if (iVar3 == -1) {
                                                  uVar2 = (*pcRam0000000180853638)(*param_2,param_3)
                                                  ;
                                                  uVar4 = (ulonglong)uVar2;
                                                  if (uVar2 != 0) goto code_r0x000180009a54;
                                                }
                                                uVar2 = (*pcRam0000000180853648)
                                                                  (param_2[1],*param_2,param_2[1]);
                                                uVar4 = (ulonglong)uVar2;
                                                if (uVar2 == 0) {
                                                  iVar3 = (*pcRam00000001808535f0)(param_2[1],0);
                                                  if (iVar3 == -1) {
                                                    uVar2 = (*pcRam0000000180853638)
                                                                      (param_2[1],param_3,param_2[1]
                                                                      );
                                                    uVar4 = (ulonglong)uVar2;
                                                    if (uVar2 != 0) goto code_r0x000180009a54;
                                                  }
                                                  uVar2 = (*pcRam0000000180853658)
                                                                    (param_2[1],uStack_28,param_2[1]
                                                                    );
                                                  uVar4 = (ulonglong)uVar2;
                                                  if (uVar2 == 0) {
                                                    uVar2 = (*pcRam00000001808536c0)
                                                                      (param_2[1],param_3,param_4);
                                                    uVar4 = (ulonglong)uVar2;
                                                    if (uVar2 == 0) {
                                                      uVar2 = (*pcRam0000000180853648)
                                                                        (param_2[1],uStack_20,
                                                                         param_2[1]);
                                                      uVar4 = (ulonglong)uVar2;
                                                      if (uVar2 == 0) {
                                                        iVar3 = (*pcRam00000001808535f0)
                                                                          (param_2[1],0);
                                                        if (iVar3 == -1) {
                                                          uVar2 = (*pcRam0000000180853638)
                                                                            (param_2[1],param_3,
                                                                             param_2[1]);
                                                          uVar4 = (ulonglong)uVar2;
                                                          if (uVar2 != 0) goto code_r0x000180009a54;
                                                        }
                                                        uVar4 = 0;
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
  }
code_r0x000180009a54:
  FUN_180012fb4(uStack_28,uStack_20,0);
  return uVar4;
}

