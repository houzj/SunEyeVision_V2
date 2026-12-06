
void FUN_180743900(longlong *param_1)

{
  longlong *plVar1;
  longlong lVar2;
  longlong *plVar3;
  undefined4 *puVar4;
  code *pcVar5;
  longlong lVar6;
  longlong lVar7;
  longlong lVar8;
  longlong **pplVar9;
  int iVar10;
  int iVar11;
  bool bVar12;
  longlong *plStack_68;
  longlong lStack_60;
  longlong lStack_58;
  longlong lStack_50;
  longlong *plStack_48;
  longlong lStack_40;
  undefined8 uStack_38;
  longlong lStack_30;
  
  lVar2 = *param_1;
  if (lVar2 == 0) {
    return;
  }
  iVar10 = 0;
  plVar1 = (longlong *)(lVar2 + 0x30);
code_r0x000180743940:
  iVar11 = 0;
  iVar10 = iVar10 + 1;
  lStack_50 = 0;
  lStack_58 = 0;
  lStack_60 = 0;
  LOCK();
  lVar7 = *plVar1;
  *plVar1 = (longlong)&plStack_68;
  UNLOCK();
  plStack_68 = plVar1;
  if (lVar7 != 0) {
    *(longlong ***)(lVar7 + 8) = &plStack_68;
    LOCK();
    lVar6 = *(longlong *)(lVar7 + 0x18);
    bVar12 = lVar6 == 0;
    if (bVar12) {
      *(longlong *)(lVar7 + 0x18) = -1;
      lVar6 = 0;
    }
    UNLOCK();
    if (!bVar12) {
      SetEvent(lVar6);
    }
    LOCK();
    UNLOCK();
    if (lStack_58 == 0) {
      lVar6 = CreateEventA(0,0,0,0);
      LOCK();
      bVar12 = lStack_58 == 0;
      lVar7 = lVar6;
      if (!bVar12) {
        lVar7 = lStack_58;
      }
      lStack_58 = lVar7;
      UNLOCK();
      if (bVar12) {
        WaitForSingleObject(lVar6,0xffffffff);
      }
      CloseHandle(lVar6);
    }
  }
  *(undefined8 *)(lVar2 + 0x60) = *(undefined8 *)(lVar2 + 0x58);
  LOCK();
  UNLOCK();
  lVar7 = lStack_60;
  if (lStack_60 == 0) {
    LOCK();
    pplVar9 = (longlong **)*plStack_68;
    if (&plStack_68 == pplVar9) {
      *plStack_68 = 0;
      pplVar9 = &plStack_68;
    }
    UNLOCK();
    if (&plStack_68 == pplVar9) goto code_r0x000180743a50;
    LOCK();
    UNLOCK();
    if (lStack_50 == 0) {
      lVar6 = CreateEventA(0,0);
      LOCK();
      bVar12 = lStack_50 == 0;
      lVar7 = lVar6;
      if (!bVar12) {
        lVar7 = lStack_50;
      }
      lStack_50 = lVar7;
      UNLOCK();
      if (bVar12) {
        WaitForSingleObject(lVar6,0xffffffff);
      }
      CloseHandle(lVar6);
    }
    LOCK();
    UNLOCK();
    lVar7 = lStack_60;
  }
code_r0x000180743a34:
  do {
    LOCK();
    lVar6 = *(longlong *)(lVar7 + 0x10);
    bVar12 = lVar6 == 0;
    if (bVar12) {
      *(longlong *)(lVar7 + 0x10) = -1;
      lVar6 = 0;
    }
    UNLOCK();
    if (!bVar12) {
      SetEvent(lVar6);
    }
code_r0x000180743a50:
    do {
      lStack_50 = 0;
      lStack_58 = 0;
      lStack_60 = 0;
      LOCK();
      lVar7 = *plVar1;
      *plVar1 = (longlong)&plStack_68;
      UNLOCK();
      plStack_68 = plVar1;
      if (lVar7 != 0) {
        *(longlong ***)(lVar7 + 8) = &plStack_68;
        LOCK();
        lVar6 = *(longlong *)(lVar7 + 0x18);
        bVar12 = lVar6 == 0;
        if (bVar12) {
          *(longlong *)(lVar7 + 0x18) = -1;
          lVar6 = 0;
        }
        UNLOCK();
        if (!bVar12) {
          SetEvent(lVar6);
        }
        LOCK();
        UNLOCK();
        if (lStack_58 == 0) {
          lVar6 = CreateEventA(0,0);
          LOCK();
          bVar12 = lStack_58 == 0;
          lVar7 = lVar6;
          if (!bVar12) {
            lVar7 = lStack_58;
          }
          lStack_58 = lVar7;
          UNLOCK();
          if (bVar12) {
            WaitForSingleObject(lVar6,0xffffffff);
          }
          CloseHandle(lVar6);
        }
      }
      plVar3 = *(longlong **)(lVar2 + 0x60);
      if (plVar3 == (longlong *)0x0) {
        LOCK();
        UNLOCK();
        if (lStack_60 == 0) {
          LOCK();
          pplVar9 = (longlong **)*plStack_68;
          if (&plStack_68 == pplVar9) {
            *plStack_68 = 0;
            pplVar9 = &plStack_68;
          }
          UNLOCK();
          if (&plStack_68 != pplVar9) {
            LOCK();
            UNLOCK();
            if (lStack_50 == 0) {
              lVar6 = CreateEventA(0);
              LOCK();
              bVar12 = lStack_50 == 0;
              lVar7 = lVar6;
              if (!bVar12) {
                lVar7 = lStack_50;
              }
              lStack_50 = lVar7;
              UNLOCK();
              if (bVar12) {
                WaitForSingleObject(lVar6);
              }
              CloseHandle(lVar6);
            }
            LOCK();
            UNLOCK();
            goto code_r0x000180743eba;
          }
        }
        else {
code_r0x000180743eba:
          LOCK();
          lVar7 = *(longlong *)(lStack_60 + 0x10);
          bVar12 = lVar7 == 0;
          if (bVar12) {
            *(longlong *)(lStack_60 + 0x10) = -1;
            lVar7 = 0;
          }
          UNLOCK();
          if (!bVar12) {
            SetEvent(lVar7);
          }
        }
        if (iVar11 == 0) {
          return;
        }
        goto code_r0x000180743940;
      }
      lStack_30 = 0;
      plStack_48 = (longlong *)(plVar3[1] + 0x10);
      uStack_38 = 0;
      lStack_40 = 0;
      LOCK();
      lVar7 = *plStack_48;
      if (lVar7 == 0) {
        *plStack_48 = (longlong)&plStack_48;
      }
      UNLOCK();
      if (lVar7 != 0) {
        LOCK();
        UNLOCK();
        if (lStack_60 == 0) {
          LOCK();
          pplVar9 = (longlong **)*plStack_68;
          if (&plStack_68 == pplVar9) {
            *plStack_68 = 0;
            pplVar9 = &plStack_68;
          }
          UNLOCK();
          if (&plStack_68 != pplVar9) {
            LOCK();
            UNLOCK();
            if (lStack_50 == 0) {
              lVar6 = CreateEventA(0);
              LOCK();
              bVar12 = lStack_50 == 0;
              lVar7 = lVar6;
              if (!bVar12) {
                lVar7 = lStack_50;
              }
              lStack_50 = lVar7;
              UNLOCK();
              if (bVar12) {
                WaitForSingleObject(lVar6);
              }
              CloseHandle(lVar6);
            }
            LOCK();
            UNLOCK();
            goto code_r0x000180743b6a;
          }
        }
        else {
code_r0x000180743b6a:
          LOCK();
          lVar7 = *(longlong *)(lStack_60 + 0x10);
          bVar12 = lVar7 == 0;
          if (bVar12) {
            *(longlong *)(lStack_60 + 0x10) = -1;
            lVar7 = 0;
          }
          UNLOCK();
          if (!bVar12) {
            SetEvent(lVar7);
          }
        }
        Sleep(0);
        goto code_r0x000180743a50;
      }
      *(longlong *)(lVar2 + 0x60) = plVar3[2];
      puVar4 = (undefined4 *)plVar3[1];
      pcVar5 = *(code **)(puVar4 + 2);
      lVar7 = TlsGetValue(*puVar4);
      TlsSetValue(*puVar4,0);
      if ((lVar7 != 0) && (iVar10 < 5)) {
        LOCK();
        UNLOCK();
        if (lStack_60 == 0) {
          LOCK();
          pplVar9 = (longlong **)*plStack_68;
          if (&plStack_68 == pplVar9) {
            *plStack_68 = 0;
            pplVar9 = &plStack_68;
          }
          UNLOCK();
          if (&plStack_68 != pplVar9) {
            LOCK();
            UNLOCK();
            if (lStack_50 == 0) {
              lVar8 = CreateEventA(0);
              LOCK();
              bVar12 = lStack_50 == 0;
              lVar6 = lVar8;
              if (!bVar12) {
                lVar6 = lStack_50;
              }
              lStack_50 = lVar6;
              UNLOCK();
              if (bVar12) {
                WaitForSingleObject(lVar8);
              }
              CloseHandle(lVar8);
            }
            LOCK();
            UNLOCK();
            goto code_r0x000180743c33;
          }
        }
        else {
code_r0x000180743c33:
          LOCK();
          lVar6 = *(longlong *)(lStack_60 + 0x10);
          bVar12 = lVar6 == 0;
          if (bVar12) {
            *(longlong *)(lStack_60 + 0x10) = -1;
            lVar6 = 0;
          }
          UNLOCK();
          if (!bVar12) {
            SetEvent(lVar6);
          }
        }
        LOCK();
        UNLOCK();
        if (lStack_40 == 0) {
          LOCK();
          pplVar9 = (longlong **)*plStack_48;
          if (&plStack_48 == pplVar9) {
            *plStack_48 = 0;
            pplVar9 = &plStack_48;
          }
          UNLOCK();
          if (&plStack_48 != pplVar9) {
            LOCK();
            UNLOCK();
            if (lStack_30 == 0) {
              lVar8 = CreateEventA(0);
              LOCK();
              bVar12 = lStack_30 == 0;
              lVar6 = lVar8;
              if (!bVar12) {
                lVar6 = lStack_30;
              }
              lStack_30 = lVar6;
              UNLOCK();
              if (bVar12) {
                WaitForSingleObject(lVar8);
              }
              CloseHandle(lVar8);
            }
            LOCK();
            UNLOCK();
            goto code_r0x000180743cb9;
          }
        }
        else {
code_r0x000180743cb9:
          LOCK();
          lVar6 = *(longlong *)(lStack_40 + 0x10);
          bVar12 = lVar6 == 0;
          if (bVar12) {
            *(longlong *)(lStack_40 + 0x10) = -1;
            lVar6 = 0;
          }
          UNLOCK();
          if (!bVar12) {
            SetEvent(lVar6);
          }
        }
        iVar11 = iVar11 + 1;
        (*pcVar5)(lVar7);
        goto code_r0x000180743a50;
      }
      lVar7 = plVar3[4];
      lVar6 = plVar3[2];
      if (lVar7 != 0) {
        *(longlong *)(lVar7 + 0x10) = lVar6;
      }
      if (lVar6 != 0) {
        *(longlong *)(lVar6 + 0x20) = lVar7;
      }
      if (*(longlong **)(*plVar3 + 0x58) == plVar3) {
        *(longlong *)(*plVar3 + 0x58) = lVar6;
      }
      if (*(longlong **)(*plVar3 + 0x60) == plVar3) {
        *(longlong *)(*plVar3 + 0x60) = lVar6;
      }
      lVar7 = plVar3[5];
      lVar6 = plVar3[3];
      if (lVar7 != 0) {
        *(longlong *)(lVar7 + 0x18) = lVar6;
      }
      if (lVar6 != 0) {
        *(longlong *)(lVar6 + 0x28) = lVar7;
      }
      if (*(longlong **)(plVar3[1] + 0x18) == plVar3) {
        *(longlong *)(plVar3[1] + 0x18) = lVar6;
      }
      free(plVar3);
      LOCK();
      UNLOCK();
      if (lStack_60 == 0) {
        LOCK();
        pplVar9 = (longlong **)*plStack_68;
        if (&plStack_68 == pplVar9) {
          *plStack_68 = 0;
          pplVar9 = &plStack_68;
        }
        UNLOCK();
        if (&plStack_68 != pplVar9) {
          LOCK();
          UNLOCK();
          if (lStack_50 == 0) {
            lVar6 = CreateEventA(0,0);
            LOCK();
            bVar12 = lStack_50 == 0;
            lVar7 = lVar6;
            if (!bVar12) {
              lVar7 = lStack_50;
            }
            lStack_50 = lVar7;
            UNLOCK();
            if (bVar12) {
              WaitForSingleObject(lVar6,0xffffffff);
            }
            CloseHandle(lVar6);
          }
          LOCK();
          UNLOCK();
          goto code_r0x000180743db6;
        }
      }
      else {
code_r0x000180743db6:
        LOCK();
        lVar7 = *(longlong *)(lStack_60 + 0x10);
        bVar12 = lVar7 == 0;
        if (bVar12) {
          *(longlong *)(lStack_60 + 0x10) = -1;
          lVar7 = 0;
        }
        UNLOCK();
        if (!bVar12) {
          SetEvent(lVar7);
        }
      }
      LOCK();
      UNLOCK();
      lVar7 = lStack_40;
      if (lStack_40 != 0) goto code_r0x000180743a34;
      LOCK();
      pplVar9 = (longlong **)*plStack_48;
      if (&plStack_48 == pplVar9) {
        *plStack_48 = 0;
        pplVar9 = &plStack_48;
      }
      UNLOCK();
    } while (&plStack_48 == pplVar9);
    LOCK();
    UNLOCK();
    if (lStack_30 == 0) {
      lVar6 = CreateEventA(0);
      LOCK();
      bVar12 = lStack_30 == 0;
      lVar7 = lVar6;
      if (!bVar12) {
        lVar7 = lStack_30;
      }
      lStack_30 = lVar7;
      UNLOCK();
      if (bVar12) {
        WaitForSingleObject(lVar6);
      }
      CloseHandle(lVar6);
    }
    LOCK();
    UNLOCK();
    lVar7 = lStack_40;
  } while( true );
}

