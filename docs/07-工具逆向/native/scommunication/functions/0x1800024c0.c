// rea decompile_all
// name: CHKR_CommunicationPCIEMqPairC::~CHKR_CommunicationPCIEMqPairC
// address: 0x1800024c0
// body: available
// range: 0x1800024c0-0x1800024c4 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* public: virtual __cdecl CHKR_CommunicationPCIEMqPairC::~CHKR_CommunicationPCIEMqPairC(void)
   __ptr64 */

void __thiscall
CHKR_CommunicationPCIEMqPairC::~CHKR_CommunicationPCIEMqPairC(CHKR_CommunicationPCIEMqPairC *this)

{
  CHKR_CommunicationPCIEMqPairC *pCStackX_8;
  
                    /* 0x24c0  111  ??1CHKR_CommunicationPCIEMqPairC@@UEAA@XZ
                       0x24c0  112  ??1CHKR_CommunicationPCIEMqPairS@@UEAA@XZ
                       0x24c0  113  ??1CHKR_CommunicationPCIEMqPub@@UEAA@XZ
                       0x24c0  114  ??1CHKR_CommunicationPCIEMqRep@@UEAA@XZ
                       0x24c0  115  ??1CHKR_CommunicationPCIEMqReq@@UEAA@XZ
                       0x24c0  116  ??1CHKR_CommunicationPCIEMqSub@@UEAA@XZ */
  *(undefined ***)this = CHKR_CommunicationPCIEMq::vftable;
  pCStackX_8 = this;
  if (*(longlong *)(this + 0x18) != 0) {
    if (DAT_18001d700 != (code *)0x0) {
      (*DAT_18001d700)();
    }
    *(undefined8 *)(this + 0x18) = 0;
  }
  *(undefined8 *)(this + 0x18) = 0;
  FUN_180003870((longlong *)(this + 8),&pCStackX_8,(longlong *)**(longlong **)(this + 8),
                *(longlong **)(this + 8));
  operator_delete(*(void **)(this + 8));
  *(undefined ***)this = CHKR_CommunicationBase::vftable;
  return;
}

