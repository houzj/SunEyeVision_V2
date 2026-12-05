
ulonglong FUN_180008d14(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,
                       undefined8 param_4,undefined8 param_5)

{
  uint uVar1;
  int iVar2;
  ulonglong uVar3;
  undefined8 uStack_48;
  undefined8 uStack_40;
  undefined8 uStack_38;
  undefined8 uStack_30;
  undefined8 auStack_28 [2];
  
  uVar3 = FUN_180012f40(&uStack_48,&uStack_38,&uStack_40,&uStack_30,auStack_28,0);
  if ((int)uVar3 != 0) {
    return uVar3;
  }
  uVar1 = (*pcRam0000000180853648)(param_4,param_2[1],uStack_48);
  uVar3 = (ulonglong)uVar1;
  if (uVar1 == 0) {
    iVar2 = (*pcRam00000001808535e8)(*param_1,*param_2);
    if ((((iVar2 == 0) && (param_2[2] != 0)) &&
        (iVar2 = (*pcRam00000001808535e8)(param_1[2]), iVar2 == 0)) &&
       ((iVar2 = (*pcRam00000001808535e8)(param_1[1],param_2[1]), iVar2 == 0 ||
        (iVar2 = (*pcRam00000001808535e8)(param_1[1],uStack_48), iVar2 == 0)))) {
      FUN_180012fb4(uStack_48,uStack_38,uStack_40,uStack_30,auStack_28[0],0);
      uVar3 = FUN_180009530(param_1,param_3,param_4,param_5);
      return uVar3;
    }
    uVar1 = (*pcRam00000001808535c0)(*param_1,uStack_40);
    uVar3 = (ulonglong)uVar1;
    if (uVar1 == 0) {
      uVar1 = (*pcRam00000001808535c0)(param_1[1],uStack_30);
      uVar3 = (ulonglong)uVar1;
      if (uVar1 == 0) {
        uVar1 = (*pcRam00000001808535c0)(param_1[2],auStack_28[0]);
        uVar3 = (ulonglong)uVar1;
        if (uVar1 == 0) {
          if (param_2[2] != 0) {
            uVar1 = (*pcRam0000000180853668)(param_2[2],uStack_48);
            uVar3 = (ulonglong)uVar1;
            if (uVar1 != 0) goto code_r0x0001800094f0;
            uVar1 = (*pcRam00000001808536c0)(uStack_48,param_4,param_5);
            uVar3 = (ulonglong)uVar1;
            if (uVar1 != 0) goto code_r0x0001800094f0;
            uVar1 = (*pcRam0000000180853658)(uStack_48,uStack_40,uStack_40);
            uVar3 = (ulonglong)uVar1;
            if (uVar1 != 0) goto code_r0x0001800094f0;
            uVar1 = (*pcRam00000001808536c0)(uStack_40,param_4,param_5);
            uVar3 = (ulonglong)uVar1;
            if (uVar1 != 0) goto code_r0x0001800094f0;
            uVar1 = (*pcRam0000000180853658)(param_2[2],uStack_48,uStack_48);
            uVar3 = (ulonglong)uVar1;
            if (uVar1 != 0) goto code_r0x0001800094f0;
            uVar1 = (*pcRam00000001808536c0)(uStack_48,param_4,param_5);
            uVar3 = (ulonglong)uVar1;
            if (uVar1 != 0) goto code_r0x0001800094f0;
            uVar1 = (*pcRam0000000180853658)(uStack_48,uStack_30,uStack_30);
            uVar3 = (ulonglong)uVar1;
            if (uVar1 != 0) goto code_r0x0001800094f0;
            uVar1 = (*pcRam00000001808536c0)(uStack_30,param_4,param_5);
            uVar3 = (ulonglong)uVar1;
            if (uVar1 != 0) goto code_r0x0001800094f0;
          }
          uVar1 = (*pcRam0000000180853668)(auStack_28[0],uStack_48);
          uVar3 = (ulonglong)uVar1;
          if (uVar1 == 0) {
            uVar1 = (*pcRam00000001808536c0)(uStack_48,param_4,param_5);
            uVar3 = (ulonglong)uVar1;
            if (uVar1 == 0) {
              uVar1 = (*pcRam0000000180853658)(*param_2,uStack_48,uStack_38);
              uVar3 = (ulonglong)uVar1;
              if (uVar1 == 0) {
                uVar1 = (*pcRam00000001808536c0)(uStack_38,param_4,param_5);
                uVar3 = (ulonglong)uVar1;
                if (uVar1 == 0) {
                  uVar1 = (*pcRam0000000180853658)(auStack_28[0],uStack_48,uStack_48);
                  uVar3 = (ulonglong)uVar1;
                  if (uVar1 == 0) {
                    uVar1 = (*pcRam00000001808536c0)(uStack_48,param_4,param_5);
                    uVar3 = (ulonglong)uVar1;
                    if (uVar1 == 0) {
                      uVar1 = (*pcRam0000000180853658)(param_2[1],uStack_48,uStack_48);
                      uVar3 = (ulonglong)uVar1;
                      if (uVar1 == 0) {
                        uVar1 = (*pcRam00000001808536c0)(uStack_48,param_4,param_5);
                        uVar3 = (ulonglong)uVar1;
                        if (uVar1 == 0) {
                          uVar1 = (*pcRam0000000180853648)(uStack_30,uStack_48,uStack_30);
                          uVar3 = (ulonglong)uVar1;
                          if (uVar1 == 0) {
                            iVar2 = (*pcRam00000001808535f0)(uStack_30,0);
                            if (iVar2 == -1) {
                              uVar1 = (*pcRam0000000180853638)(uStack_30,param_4,uStack_30);
                              uVar3 = (ulonglong)uVar1;
                              if (uVar1 != 0) goto code_r0x0001800094f0;
                            }
                            uVar1 = (*pcRam0000000180853638)(uStack_48,uStack_48,uStack_48);
                            uVar3 = (ulonglong)uVar1;
                            if (uVar1 == 0) {
                              iVar2 = (*pcRam00000001808535e8)(uStack_48,param_4);
                              if (iVar2 != -1) {
                                uVar1 = (*pcRam0000000180853648)(uStack_48,param_4,uStack_48);
                                uVar3 = (ulonglong)uVar1;
                                if (uVar1 != 0) goto code_r0x0001800094f0;
                              }
                              uVar1 = (*pcRam0000000180853638)(uStack_48,uStack_30,uStack_48);
                              uVar3 = (ulonglong)uVar1;
                              if (uVar1 == 0) {
                                iVar2 = (*pcRam00000001808535e8)(uStack_48,param_4);
                                if (iVar2 != -1) {
                                  uVar1 = (*pcRam0000000180853648)(uStack_48,param_4,uStack_48);
                                  uVar3 = (ulonglong)uVar1;
                                  if (uVar1 != 0) goto code_r0x0001800094f0;
                                }
                                uVar1 = (*pcRam0000000180853648)(uStack_40,uStack_38,uStack_40);
                                uVar3 = (ulonglong)uVar1;
                                if (uVar1 == 0) {
                                  iVar2 = (*pcRam00000001808535f0)(uStack_40,0);
                                  if (iVar2 == -1) {
                                    uVar1 = (*pcRam0000000180853638)(uStack_40,param_4,uStack_40);
                                    uVar3 = (ulonglong)uVar1;
                                    if (uVar1 != 0) goto code_r0x0001800094f0;
                                  }
                                  uVar1 = (*pcRam0000000180853638)(uStack_38,uStack_38,uStack_38);
                                  uVar3 = (ulonglong)uVar1;
                                  if (uVar1 == 0) {
                                    iVar2 = (*pcRam00000001808535e8)(uStack_38,param_4);
                                    if (iVar2 != -1) {
                                      uVar1 = (*pcRam0000000180853648)(uStack_38,param_4,uStack_38);
                                      uVar3 = (ulonglong)uVar1;
                                      if (uVar1 != 0) goto code_r0x0001800094f0;
                                    }
                                    uVar1 = (*pcRam0000000180853638)(uStack_38,uStack_40,uStack_38);
                                    uVar3 = (ulonglong)uVar1;
                                    if (uVar1 == 0) {
                                      iVar2 = (*pcRam00000001808535e8)(uStack_38,param_4);
                                      if (iVar2 != -1) {
                                        uVar1 = (*pcRam0000000180853648)
                                                          (uStack_38,param_4,uStack_38);
                                        uVar3 = (ulonglong)uVar1;
                                        if (uVar1 != 0) goto code_r0x0001800094f0;
                                      }
                                      if (param_2[2] != 0) {
                                        uVar1 = (*pcRam0000000180853658)
                                                          (auStack_28[0],param_2[2],auStack_28[0]);
                                        uVar3 = (ulonglong)uVar1;
                                        if (uVar1 != 0) goto code_r0x0001800094f0;
                                        uVar1 = (*pcRam00000001808536c0)
                                                          (auStack_28[0],param_4,param_5);
                                        uVar3 = (ulonglong)uVar1;
                                        if (uVar1 != 0) goto code_r0x0001800094f0;
                                      }
                                      uVar1 = (*pcRam0000000180853658)
                                                        (auStack_28[0],uStack_40,auStack_28[0]);
                                      uVar3 = (ulonglong)uVar1;
                                      if (uVar1 == 0) {
                                        uVar1 = (*pcRam00000001808536c0)
                                                          (auStack_28[0],param_4,param_5);
                                        uVar3 = (ulonglong)uVar1;
                                        if (uVar1 == 0) {
                                          uVar1 = (*pcRam0000000180853658)
                                                            (uStack_48,uStack_40,uStack_48);
                                          uVar3 = (ulonglong)uVar1;
                                          if (uVar1 == 0) {
                                            uVar1 = (*pcRam00000001808536c0)
                                                              (uStack_48,param_4,param_5);
                                            uVar3 = (ulonglong)uVar1;
                                            if (uVar1 == 0) {
                                              uVar1 = (*pcRam0000000180853668)(uStack_40,uStack_40);
                                              uVar3 = (ulonglong)uVar1;
                                              if (uVar1 == 0) {
                                                uVar1 = (*pcRam00000001808536c0)
                                                                  (uStack_40,param_4,param_5);
                                                uVar3 = (ulonglong)uVar1;
                                                if (uVar1 == 0) {
                                                  uVar1 = (*pcRam0000000180853658)
                                                                    (uStack_38,uStack_40,uStack_38);
                                                  uVar3 = (ulonglong)uVar1;
                                                  if (uVar1 == 0) {
                                                    uVar1 = (*pcRam00000001808536c0)
                                                                      (uStack_38,param_4,param_5);
                                                    uVar3 = (ulonglong)uVar1;
                                                    if (uVar1 == 0) {
                                                      uVar1 = (*pcRam0000000180853658)
                                                                        (uStack_48,uStack_40,
                                                                         uStack_48);
                                                      uVar3 = (ulonglong)uVar1;
                                                      if (uVar1 == 0) {
                                                        uVar1 = (*pcRam00000001808536c0)
                                                                          (uStack_48,param_4,param_5
                                                                          );
                                                        uVar3 = (ulonglong)uVar1;
                                                        if (uVar1 == 0) {
                                                          uVar1 = (*pcRam0000000180853668)
                                                                            (uStack_30,uStack_40);
                                                          uVar3 = (ulonglong)uVar1;
                                                          if (uVar1 == 0) {
                                                            uVar1 = (*pcRam00000001808536c0)
                                                                              (uStack_40,param_4,
                                                                               param_5);
                                                            uVar3 = (ulonglong)uVar1;
                                                            if (uVar1 == 0) {
                                                              uVar1 = (*pcRam0000000180853648)
                                                                                (uStack_40,uStack_38
                                                                                 ,uStack_40);
                                                              uVar3 = (ulonglong)uVar1;
                                                              if (uVar1 == 0) {
                                                                iVar2 = (*pcRam00000001808535f0)
                                                                                  (uStack_40,0);
                                                                if (iVar2 == -1) {
                                                                  uVar1 = (*pcRam0000000180853638)
                                                                                    (uStack_40,
                                                                                     param_4,
                                                  uStack_40);
                                                  uVar3 = (ulonglong)uVar1;
                                                  if (uVar1 != 0) goto code_r0x0001800094f0;
                                                  }
                                                  uVar1 = (*pcRam0000000180853648)
                                                                    (uStack_38,uStack_40,uStack_38);
                                                  uVar3 = (ulonglong)uVar1;
                                                  if (uVar1 == 0) {
                                                    iVar2 = (*pcRam00000001808535f0)(uStack_38,0);
                                                    if (iVar2 == -1) {
                                                      uVar1 = (*pcRam0000000180853638)
                                                                        (uStack_38,param_4,uStack_38
                                                                        );
                                                      uVar3 = (ulonglong)uVar1;
                                                      if (uVar1 != 0) goto code_r0x0001800094f0;
                                                    }
                                                    uVar1 = (*pcRam0000000180853648)
                                                                      (uStack_38,uStack_40,uStack_38
                                                                      );
                                                    uVar3 = (ulonglong)uVar1;
                                                    if (uVar1 == 0) {
                                                      iVar2 = (*pcRam00000001808535f0)(uStack_38,0);
                                                      if (iVar2 == -1) {
                                                        uVar1 = (*pcRam0000000180853638)
                                                                          (uStack_38,param_4,
                                                                           uStack_38);
                                                        uVar3 = (ulonglong)uVar1;
                                                        if (uVar1 != 0) goto code_r0x0001800094f0;
                                                      }
                                                      uVar1 = (*pcRam0000000180853658)
                                                                        (uStack_38,uStack_30,
                                                                         uStack_38);
                                                      uVar3 = (ulonglong)uVar1;
                                                      if (uVar1 == 0) {
                                                        uVar1 = (*pcRam00000001808536c0)
                                                                          (uStack_38,param_4,param_5
                                                                          );
                                                        uVar3 = (ulonglong)uVar1;
                                                        if (uVar1 == 0) {
                                                          uVar1 = (*pcRam0000000180853648)
                                                                            (uStack_38,uStack_48,
                                                                             uStack_30);
                                                          uVar3 = (ulonglong)uVar1;
                                                          if (uVar1 == 0) {
                                                            iVar2 = (*pcRam00000001808535f0)
                                                                              (uStack_30,0);
                                                            if (iVar2 == -1) {
                                                              uVar1 = (*pcRam0000000180853638)
                                                                                (uStack_30,param_4,
                                                                                 uStack_30);
                                                              uVar3 = (ulonglong)uVar1;
                                                              if (uVar1 != 0)
                                                              goto code_r0x0001800094f0;
                                                            }
                                                            iVar2 = (*pcRam00000001808535e0)
                                                                              (uStack_30);
                                                            if (iVar2 < 1) {
                                                              uVar1 = 0;
                                                            }
                                                            else {
                                                              uVar1 = (*pcRam00000001808535d8)
                                                                                (uStack_30,0);
                                                              uVar1 = uVar1 & 1;
                                                            }
                                                            if (uVar1 != 0) {
                                                              uVar1 = (*pcRam0000000180853638)
                                                                                (uStack_30,param_4,
                                                                                 uStack_30);
                                                              uVar3 = (ulonglong)uVar1;
                                                              if (uVar1 != 0)
                                                              goto code_r0x0001800094f0;
                                                            }
                                                            uVar1 = (*pcRam0000000180853678)
                                                                              (uStack_30,uStack_30);
                                                            uVar3 = (ulonglong)uVar1;
                                                            if (uVar1 == 0) {
                                                              uVar1 = (*pcRam00000001808535c0)
                                                                                (uStack_40,*param_3)
                                                              ;
                                                              uVar3 = (ulonglong)uVar1;
                                                              if (uVar1 == 0) {
                                                                uVar1 = (*pcRam00000001808535c0)
                                                                                  (uStack_30,
                                                                                   param_3[1]);
                                                                uVar3 = (ulonglong)uVar1;
                                                                if (uVar1 == 0) {
                                                                  uVar1 = (*pcRam00000001808535c0)
                                                                                    (auStack_28[0],
                                                                                     param_3[2]);
                                                                  uVar3 = (ulonglong)uVar1;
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
code_r0x0001800094f0:
  FUN_180012fb4(uStack_48,uStack_38,uStack_40,uStack_30,auStack_28[0],0);
  return uVar3;
}

