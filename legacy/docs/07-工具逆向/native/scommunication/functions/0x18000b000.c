// rea decompile_all
// name: CHKR_CommunicationZeromqStream::CHKR_CommunicationZeromqStream
// address: 0x18000b000
// body: available
// range: 0x18000b000-0x18000b09c inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* public: __cdecl CHKR_CommunicationZeromqStream::CHKR_CommunicationZeromqStream(void * __ptr64)
   __ptr64 */

CHKR_CommunicationZeromqStream * __thiscall
CHKR_CommunicationZeromqStream::CHKR_CommunicationZeromqStream
          (CHKR_CommunicationZeromqStream *this,void *param_1)

{
  void *_Dst;
  undefined8 uVar1;
  
                    /* 0xb000  70  ??0CHKR_CommunicationZeromqStream@@QEAA@PEAX@Z */
  *(undefined ***)this = CHKR_CommunicationZeromq::vftable;
  *(undefined8 *)(this + 8) = 0;
  *(undefined8 *)(this + 0x18) = 0;
  _Dst = malloc(0x100000);
  *(void **)(this + 0x10) = _Dst;
  if (_Dst != (void *)0x0) {
    *(undefined8 *)(this + 0x18) = 0x100000;
    memset(_Dst,0,0x100000);
  }
  *(undefined ***)this = vftable;
  if (((*(longlong *)(this + 8) == 0) && (param_1 != (void *)0x0)) && (DAT_18001d7e8 != (code *)0x0)
     ) {
    uVar1 = (*DAT_18001d7e8)(param_1,0xb);
    *(undefined8 *)(this + 8) = uVar1;
  }
  return this;
}

