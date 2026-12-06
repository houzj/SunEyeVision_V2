
int FUN_180008100(undefined8 *param_1,undefined8 param_2,undefined8 param_3)

{
  int iVar1;
  undefined8 uStackX_20;
  undefined8 auStack_28 [2];
  
  iVar1 = FUN_180012f40(&uStackX_20,auStack_28,0);
  if (iVar1 == 0) {
    iVar1 = (*pcRam00000001808536c0)(param_1[2],param_2,param_3);
    if (iVar1 == 0) {
      iVar1 = (*pcRam00000001808536a8)(param_1[2],param_2,uStackX_20);
      if (iVar1 == 0) {
        iVar1 = (*pcRam0000000180853668)(uStackX_20,auStack_28[0]);
        if (iVar1 == 0) {
          iVar1 = (*pcRam0000000180853670)(auStack_28[0],param_2,0,auStack_28[0]);
          if (iVar1 == 0) {
            iVar1 = (*pcRam0000000180853658)(uStackX_20,auStack_28[0],uStackX_20);
            if (iVar1 == 0) {
              iVar1 = (*pcRam0000000180853670)(uStackX_20,param_2,0,uStackX_20);
              if (iVar1 == 0) {
                iVar1 = (*pcRam0000000180853658)(*param_1,auStack_28[0]);
                if (iVar1 == 0) {
                  iVar1 = (*pcRam00000001808536c0)(*param_1,param_2,param_3);
                  if (iVar1 == 0) {
                    iVar1 = (*pcRam0000000180853658)(param_1[1],uStackX_20,param_1[1]);
                    if (iVar1 == 0) {
                      iVar1 = (*pcRam00000001808536c0)(param_1[1],param_2,param_3);
                      if (iVar1 == 0) {
                        iVar1 = (*pcRam00000001808535c8)(param_1[2],1);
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
    FUN_180012fb4(uStackX_20,auStack_28[0],0);
  }
  else {
    iVar1 = 0xd;
  }
  return iVar1;
}

