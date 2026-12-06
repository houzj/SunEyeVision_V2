
void FUN_1801e64f0(longlong *param_1)

{
  longlong *plVar1;
  longlong lVar2;
  longlong *_Memory;
  DWORD *pDVar3;
  code *pcVar4;
  longlong lVar5;
  HANDLE pvVar6;
  LPVOID pvVar7;
  HANDLE pvVar8;
  longlong **pplVar9;
  longlong lVar10;
  int iVar11;
  int iVar12;
  bool bVar13;
  longlong *local_68;
  longlong local_60;
  HANDLE local_58;
  HANDLE local_50;
  longlong *local_48;
  longlong local_40;
  undefined8 local_38;
  HANDLE local_30;
  
  lVar2 = *param_1;
  if (lVar2 == 0) {
    return;
  }
  iVar11 = 0;
  plVar1 = (longlong *)(lVar2 + 0x30);
LAB_1801e6530:
  iVar12 = 0;
  iVar11 = iVar11 + 1;
  local_50 = (HANDLE)0x0;
  local_58 = (HANDLE)0x0;
  local_60 = 0;
  LOCK();
  lVar10 = *plVar1;
  *plVar1 = (longlong)&local_68;
  UNLOCK();
  local_68 = plVar1;
  if (lVar10 != 0) {
    *(longlong ***)(lVar10 + 8) = &local_68;
    LOCK();
    pvVar8 = *(HANDLE *)(lVar10 + 0x18);
    bVar13 = pvVar8 == (HANDLE)0x0;
    if (bVar13) {
      *(longlong *)(lVar10 + 0x18) = -1;
      pvVar8 = (HANDLE)0x0;
    }
    UNLOCK();
    if (!bVar13) {
      SetEvent(pvVar8);
    }
    LOCK();
    UNLOCK();
    if (local_58 == (HANDLE)0x0) {
      pvVar6 = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
      LOCK();
      bVar13 = local_58 == (HANDLE)0x0;
      pvVar8 = pvVar6;
      if (!bVar13) {
        pvVar8 = local_58;
      }
      local_58 = pvVar8;
      UNLOCK();
      if (bVar13) {
        WaitForSingleObject(pvVar6,0xffffffff);
      }
      CloseHandle(pvVar6);
    }
  }
  *(undefined8 *)(lVar2 + 0x60) = *(undefined8 *)(lVar2 + 0x58);
  LOCK();
  UNLOCK();
  lVar10 = local_60;
  if (local_60 == 0) {
    LOCK();
    pplVar9 = (longlong **)*local_68;
    if (&local_68 == pplVar9) {
      *local_68 = 0;
      pplVar9 = &local_68;
    }
    UNLOCK();
    if (&local_68 == pplVar9) goto LAB_1801e6640;
    LOCK();
    UNLOCK();
    if (local_50 == (HANDLE)0x0) {
      pvVar6 = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
      LOCK();
      bVar13 = local_50 == (HANDLE)0x0;
      pvVar8 = pvVar6;
      if (!bVar13) {
        pvVar8 = local_50;
      }
      local_50 = pvVar8;
      UNLOCK();
      if (bVar13) {
        WaitForSingleObject(pvVar6,0xffffffff);
      }
      CloseHandle(pvVar6);
    }
    LOCK();
    UNLOCK();
    lVar10 = local_60;
  }
LAB_1801e6624:
  do {
    LOCK();
    pvVar8 = *(HANDLE *)(lVar10 + 0x10);
    bVar13 = pvVar8 == (HANDLE)0x0;
    if (bVar13) {
      *(longlong *)(lVar10 + 0x10) = -1;
      pvVar8 = (HANDLE)0x0;
    }
    UNLOCK();
    if (!bVar13) {
      SetEvent(pvVar8);
    }
LAB_1801e6640:
    do {
      local_50 = (HANDLE)0x0;
      local_58 = (HANDLE)0x0;
      local_60 = 0;
      LOCK();
      lVar10 = *plVar1;
      *plVar1 = (longlong)&local_68;
      UNLOCK();
      local_68 = plVar1;
      if (lVar10 != 0) {
        *(longlong ***)(lVar10 + 8) = &local_68;
        LOCK();
        pvVar8 = *(HANDLE *)(lVar10 + 0x18);
        bVar13 = pvVar8 == (HANDLE)0x0;
        if (bVar13) {
          *(longlong *)(lVar10 + 0x18) = -1;
          pvVar8 = (HANDLE)0x0;
        }
        UNLOCK();
        if (!bVar13) {
          SetEvent(pvVar8);
        }
        LOCK();
        UNLOCK();
        if (local_58 == (HANDLE)0x0) {
          pvVar6 = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
          LOCK();
          bVar13 = local_58 == (HANDLE)0x0;
          pvVar8 = pvVar6;
          if (!bVar13) {
            pvVar8 = local_58;
          }
          local_58 = pvVar8;
          UNLOCK();
          if (bVar13) {
            WaitForSingleObject(pvVar6,0xffffffff);
          }
          CloseHandle(pvVar6);
        }
      }
      _Memory = *(longlong **)(lVar2 + 0x60);
      if (_Memory == (longlong *)0x0) {
        LOCK();
        UNLOCK();
        if (local_60 == 0) {
          LOCK();
          pplVar9 = (longlong **)*local_68;
          if (&local_68 == pplVar9) {
            *local_68 = 0;
            pplVar9 = &local_68;
          }
          UNLOCK();
          if (&local_68 != pplVar9) {
            LOCK();
            UNLOCK();
            if (local_50 == (HANDLE)0x0) {
              pvVar6 = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
              LOCK();
              bVar13 = local_50 == (HANDLE)0x0;
              pvVar8 = pvVar6;
              if (!bVar13) {
                pvVar8 = local_50;
              }
              local_50 = pvVar8;
              UNLOCK();
              if (bVar13) {
                WaitForSingleObject(pvVar6,0xffffffff);
              }
              CloseHandle(pvVar6);
            }
            LOCK();
            UNLOCK();
            goto LAB_1801e6aaa;
          }
        }
        else {
LAB_1801e6aaa:
          LOCK();
          pvVar8 = *(HANDLE *)(local_60 + 0x10);
          bVar13 = pvVar8 == (HANDLE)0x0;
          if (bVar13) {
            *(longlong *)(local_60 + 0x10) = -1;
            pvVar8 = (HANDLE)0x0;
          }
          UNLOCK();
          if (!bVar13) {
            SetEvent(pvVar8);
          }
        }
        if (iVar12 == 0) {
          return;
        }
        goto LAB_1801e6530;
      }
      local_30 = (HANDLE)0x0;
      local_48 = (longlong *)(_Memory[1] + 0x10);
      local_38 = 0;
      local_40 = 0;
      LOCK();
      lVar10 = *local_48;
      if (lVar10 == 0) {
        *local_48 = (longlong)&local_48;
      }
      UNLOCK();
      if (lVar10 != 0) {
        LOCK();
        UNLOCK();
        if (local_60 == 0) {
          LOCK();
          pplVar9 = (longlong **)*local_68;
          if (&local_68 == pplVar9) {
            *local_68 = 0;
            pplVar9 = &local_68;
          }
          UNLOCK();
          if (&local_68 != pplVar9) {
            LOCK();
            UNLOCK();
            if (local_50 == (HANDLE)0x0) {
              pvVar6 = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
              LOCK();
              bVar13 = local_50 == (HANDLE)0x0;
              pvVar8 = pvVar6;
              if (!bVar13) {
                pvVar8 = local_50;
              }
              local_50 = pvVar8;
              UNLOCK();
              if (bVar13) {
                WaitForSingleObject(pvVar6,0xffffffff);
              }
              CloseHandle(pvVar6);
            }
            LOCK();
            UNLOCK();
            goto LAB_1801e675a;
          }
        }
        else {
LAB_1801e675a:
          LOCK();
          pvVar8 = *(HANDLE *)(local_60 + 0x10);
          bVar13 = pvVar8 == (HANDLE)0x0;
          if (bVar13) {
            *(longlong *)(local_60 + 0x10) = -1;
            pvVar8 = (HANDLE)0x0;
          }
          UNLOCK();
          if (!bVar13) {
            SetEvent(pvVar8);
          }
        }
        Sleep(0);
        goto LAB_1801e6640;
      }
      *(longlong *)(lVar2 + 0x60) = _Memory[2];
      pDVar3 = (DWORD *)_Memory[1];
      pcVar4 = *(code **)(pDVar3 + 2);
      pvVar7 = TlsGetValue(*pDVar3);
      TlsSetValue(*pDVar3,(LPVOID)0x0);
      if ((pvVar7 != (LPVOID)0x0) && (iVar11 < 5)) {
        LOCK();
        UNLOCK();
        if (local_60 == 0) {
          LOCK();
          pplVar9 = (longlong **)*local_68;
          if (&local_68 == pplVar9) {
            *local_68 = 0;
            pplVar9 = &local_68;
          }
          UNLOCK();
          if (&local_68 != pplVar9) {
            LOCK();
            UNLOCK();
            if (local_50 == (HANDLE)0x0) {
              pvVar6 = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
              LOCK();
              bVar13 = local_50 == (HANDLE)0x0;
              pvVar8 = pvVar6;
              if (!bVar13) {
                pvVar8 = local_50;
              }
              local_50 = pvVar8;
              UNLOCK();
              if (bVar13) {
                WaitForSingleObject(pvVar6,0xffffffff);
              }
              CloseHandle(pvVar6);
            }
            LOCK();
            UNLOCK();
            goto LAB_1801e6823;
          }
        }
        else {
LAB_1801e6823:
          LOCK();
          pvVar8 = *(HANDLE *)(local_60 + 0x10);
          bVar13 = pvVar8 == (HANDLE)0x0;
          if (bVar13) {
            *(longlong *)(local_60 + 0x10) = -1;
            pvVar8 = (HANDLE)0x0;
          }
          UNLOCK();
          if (!bVar13) {
            SetEvent(pvVar8);
          }
        }
        LOCK();
        UNLOCK();
        if (local_40 == 0) {
          LOCK();
          pplVar9 = (longlong **)*local_48;
          if (&local_48 == pplVar9) {
            *local_48 = 0;
            pplVar9 = &local_48;
          }
          UNLOCK();
          if (&local_48 != pplVar9) {
            LOCK();
            UNLOCK();
            if (local_30 == (HANDLE)0x0) {
              pvVar6 = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
              LOCK();
              bVar13 = local_30 == (HANDLE)0x0;
              pvVar8 = pvVar6;
              if (!bVar13) {
                pvVar8 = local_30;
              }
              local_30 = pvVar8;
              UNLOCK();
              if (bVar13) {
                WaitForSingleObject(pvVar6,0xffffffff);
              }
              CloseHandle(pvVar6);
            }
            LOCK();
            UNLOCK();
            goto LAB_1801e68a9;
          }
        }
        else {
LAB_1801e68a9:
          LOCK();
          pvVar8 = *(HANDLE *)(local_40 + 0x10);
          bVar13 = pvVar8 == (HANDLE)0x0;
          if (bVar13) {
            *(longlong *)(local_40 + 0x10) = -1;
            pvVar8 = (HANDLE)0x0;
          }
          UNLOCK();
          if (!bVar13) {
            SetEvent(pvVar8);
          }
        }
        iVar12 = iVar12 + 1;
        (*pcVar4)(pvVar7);
        goto LAB_1801e6640;
      }
      lVar10 = _Memory[4];
      lVar5 = _Memory[2];
      if (lVar10 != 0) {
        *(longlong *)(lVar10 + 0x10) = lVar5;
      }
      if (lVar5 != 0) {
        *(longlong *)(lVar5 + 0x20) = lVar10;
      }
      if (*(longlong **)(*_Memory + 0x58) == _Memory) {
        *(longlong *)(*_Memory + 0x58) = lVar5;
      }
      if (*(longlong **)(*_Memory + 0x60) == _Memory) {
        *(longlong *)(*_Memory + 0x60) = lVar5;
      }
      lVar10 = _Memory[5];
      lVar5 = _Memory[3];
      if (lVar10 != 0) {
        *(longlong *)(lVar10 + 0x18) = lVar5;
      }
      if (lVar5 != 0) {
        *(longlong *)(lVar5 + 0x28) = lVar10;
      }
      if (*(longlong **)(_Memory[1] + 0x18) == _Memory) {
        *(longlong *)(_Memory[1] + 0x18) = lVar5;
      }
      free(_Memory);
      LOCK();
      UNLOCK();
      if (local_60 == 0) {
        LOCK();
        pplVar9 = (longlong **)*local_68;
        if (&local_68 == pplVar9) {
          *local_68 = 0;
          pplVar9 = &local_68;
        }
        UNLOCK();
        if (&local_68 != pplVar9) {
          LOCK();
          UNLOCK();
          if (local_50 == (HANDLE)0x0) {
            pvVar6 = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
            LOCK();
            bVar13 = local_50 == (HANDLE)0x0;
            pvVar8 = pvVar6;
            if (!bVar13) {
              pvVar8 = local_50;
            }
            local_50 = pvVar8;
            UNLOCK();
            if (bVar13) {
              WaitForSingleObject(pvVar6,0xffffffff);
            }
            CloseHandle(pvVar6);
          }
          LOCK();
          UNLOCK();
          goto LAB_1801e69a6;
        }
      }
      else {
LAB_1801e69a6:
        LOCK();
        pvVar8 = *(HANDLE *)(local_60 + 0x10);
        bVar13 = pvVar8 == (HANDLE)0x0;
        if (bVar13) {
          *(longlong *)(local_60 + 0x10) = -1;
          pvVar8 = (HANDLE)0x0;
        }
        UNLOCK();
        if (!bVar13) {
          SetEvent(pvVar8);
        }
      }
      LOCK();
      UNLOCK();
      lVar10 = local_40;
      if (local_40 != 0) goto LAB_1801e6624;
      LOCK();
      pplVar9 = (longlong **)*local_48;
      if (&local_48 == pplVar9) {
        *local_48 = 0;
        pplVar9 = &local_48;
      }
      UNLOCK();
    } while (&local_48 == pplVar9);
    LOCK();
    UNLOCK();
    if (local_30 == (HANDLE)0x0) {
      pvVar6 = CreateEventA((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCSTR)0x0);
      LOCK();
      bVar13 = local_30 == (HANDLE)0x0;
      pvVar8 = pvVar6;
      if (!bVar13) {
        pvVar8 = local_30;
      }
      local_30 = pvVar8;
      UNLOCK();
      if (bVar13) {
        WaitForSingleObject(pvVar6,0xffffffff);
      }
      CloseHandle(pvVar6);
    }
    LOCK();
    UNLOCK();
    lVar10 = local_40;
  } while( true );
}

